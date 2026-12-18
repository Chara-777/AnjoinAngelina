using AnjoinAngelina.AnjoinAngelinaCode.Vfx;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 企鹅物流员工（召唤物）：
/// 1. 玩家回合结束时按自己的循环行动；
/// 2. 头顶显示下一步意图（攻击 / 强化 / 格挡）；
/// 3. 不替玩家挡伤害，但玩家被敌方攻击掉血时，它也会掉等量生命。
/// </summary>
[RegisterPower]
public sealed class PenguinEmployeePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/PenguinLogistics.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/PenguinLogistics.png");

    /// <summary>0 = 1 号员工（2x5 / 5 伤害 + 3 格挡），1 = 2 号员工（6 / 6 / 1 能量）。</summary>
    [SavedProperty]
    public int Variant { get; set; }

    private int _step;

    [SavedProperty]
    public int Step
    {
        get => _step;
        set => _step = value;
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !base.Owner.IsAlive
            || base.Owner.Monster is not (Monsters.PenguinEmployee1 or Monsters.PenguinEmployee2))
        {
            return;
        }

        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        try
        {
            if (Variant == 0)
            {
                // 1 号员工：攻击 2 点 5 次 -> 攻击 5 点并给玩家 3 点格挡，循环。
                if (_step % 2 == 0)
                {
                    Monsters.SummonVisuals.Play(base.Owner, "attack");
                    await AttackRandom(choiceContext, combatState, 2m, 5);
                }
                else
                {
                    await AttackRandom(choiceContext, combatState, 5m, 1);
                    await GainBlockToOwner(3m);
                }
            }
            else
            {
                // 2 号员工：攻击 6 -> 攻击 6 -> 给召唤者 1 点能量（特殊行动），循环。
                int phase = _step % 3;
                if (phase < 2)
                {
                    Monsters.SummonVisuals.Play(base.Owner, "attack");
                    await AttackRandom(choiceContext, combatState, 6m, 1);
                }
                else
                {
                    // 特殊行动：带黄色光束的攻击 + 下回合 +1 能量。
                    Monsters.SummonVisuals.Play(base.Owner, "special");
                    await SpecialAttack(choiceContext, combatState);

                    if (base.Owner.PetOwner != null)
                    {
                        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext,
                            base.Owner.PetOwner.Creature, 1m, base.Owner, null);
                    }
                }
            }

            _step++;

            // 行动完先把意图淡出，下一回合开始时再淡入新意图。
            await SummonIntentDisplay.Hide(base.Owner);
        }
        catch (OperationCanceledException)
        {
            // 战斗结束导致动作取消：不要把这个异常抛回动作队列，否则会留下 Canceled 状态的动作。
        }
    }

    /// <summary>
    /// 刷新召唤物头顶的意图。
    /// 伤害类显示攻击意图，给能量/格挡这类收益显示强化或格挡意图。
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (base.Owner.PetOwner == player)
        {
            Monsters.SummonPositioning.Apply(player);

            // 回合开始：先淡出旧意图，再淡入本回合要执行的意图（和怪物一致）。
            await SummonIntentDisplay.Hide(base.Owner);
            RefreshIntent();
        }

        await Task.CompletedTask;
    }

    public void RefreshIntent()
    {
        if (!base.Owner.IsAlive
            || base.Owner.Monster is not (Monsters.PenguinEmployee1 or Monsters.PenguinEmployee2))
        {
            return;
        }

        SummonIntentDisplay.Show(base.Owner, BuildNextIntents());
    }

    private AbstractIntent[] BuildNextIntents()
    {
        if (Variant == 0)
        {
            return _step % 2 == 0
                ? new AbstractIntent[] { new MultiAttackIntent(2, 5) }
                : new AbstractIntent[] { new SingleAttackIntent(5), new DefendIntent() };
        }

        // 特殊行动：攻击 + 强化（下回合给能量），显示一个攻击意图和一个强化意图。
        return _step % 3 < 2
            ? new AbstractIntent[] { new SingleAttackIntent(6) }
            : new AbstractIntent[] { new MultiAttackIntent(6, 2), new BuffIntent() };
    }

    private async Task AttackRandom(
        PlayerChoiceContext choiceContext,
        ICombatState combatState,
        decimal damagePerHit,
        int hits)
    {
        // 召唤物不是 Osty，不能走 AttackCommand.FromOsty，这里直接逐段造成伤害。
        for (int i = 0; i < hits; i++)
        {
            List<Creature> enemies = combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
            if (enemies.Count == 0)
            {
                return;
            }

            Creature target = combatState.RunState.Rng.CombatTargets.NextItem(enemies);
            await CreatureCmd.Damage(choiceContext, new List<Creature> { target },
                damagePerHit, ValueProp.Move, base.Owner);
        }
    }

    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature,
        CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == base.Owner)
        {
            Monsters.SummonVisuals.Play(creature, "die");
        }

        return Task.CompletedTask;
    }

    /// <summary>特殊行动：对随机敌人造成 6 点伤害，并对目标降下黄色光束。</summary>
    private async Task SpecialAttack(PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        List<Creature> targets = combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
        if (targets.Count == 0)
        {
            return;
        }

        // 特殊行动（强化攻击）：举刀后，结构物从天上落到每个敌人头上，落地即造成伤害。
        const float windup = 0.25f;
        const float fallTime = 0.10f;
        const float betweenHits = 0.45f;

        await Cmd.Wait(windup);
        YellowStructureVfx.SpawnOnAllEnemies(combatState);
        await Cmd.Wait(fallTime);
        await CreatureCmd.Damage(choiceContext, AllEnemies(combatState),
            6m, ValueProp.Move, base.Owner);

        await Cmd.Wait(betweenHits);
        YellowStructureVfx.SpawnOnAllEnemies(combatState);
        await Cmd.Wait(fallTime);
        await CreatureCmd.Damage(choiceContext, AllEnemies(combatState),
            6m, ValueProp.Move, base.Owner);
    }

    private static List<Creature> AllEnemies(ICombatState combatState)
    {
        return combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
    }

    private async Task GainBlockToOwner(decimal amount)
    {
        Player? owner = base.Owner.PetOwner;
        if (owner == null)
        {
            return;
        }
        await CreatureCmd.GainBlock(owner.Creature, amount, ValueProp.Unpowered, null);
    }

    /// <summary>
    /// 玩家被敌方攻击掉血时，召唤物也失去等量生命（不替玩家承担伤害）。
    /// </summary>
    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (!base.Owner.IsAlive)
        {
            return;
        }

        if (command.Attacker == null || command.Attacker.Side != CombatSide.Enemy)
        {
            return;
        }

        decimal total = command.Results
            .SelectMany(r => r)
            .Where(r => r.Receiver.IsPlayer)
            .Sum(r => r.UnblockedDamage);

        if (total <= 0m)
        {
            return;
        }

        Monsters.SummonVisuals.Play(base.Owner, "hit");

        await CreatureCmd.Damage(choiceContext, base.Owner, total, ValueProp.Unblockable, null, null);
    }
}

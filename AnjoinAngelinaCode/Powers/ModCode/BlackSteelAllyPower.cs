using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using AnjoinAngelina.AnjoinAngelinaCode;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 黑钢盟友：替玩家承担未被格挡的伤害（玩家不掉血），挨打后对伤害来源造成 Amount 点伤害，
/// 并且每次受伤时让召唤者获得 1 点技力。
/// </summary>
[RegisterPower]
public sealed class BlackSteelAllyPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/BlackSteel.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/BlackSteel.png");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Thorns", 6m),
    ];

    [SavedProperty]
    public int LimeGain { get; set; } = 1;

    private bool _hurtThisTurn;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == base.Owner)
        {
            _hurtThisTurn = false;
        }

        await Task.CompletedTask;
    }

    /// <summary>把玩家将要受到的未被格挡伤害（含中毒等直接伤害）转移到盟友身上。</summary>
    public override Creature ModifyUnblockedDamageTarget(Creature target, decimal amount, ValueProp props, Creature? dealer)
    {
        if (!base.Owner.IsAlive || base.Owner.PetOwner?.Creature != target)
        {
            return target;
        }

        // 不限制伤害类型：攻击、中毒、燃烧等未格挡伤害都会被转移。
        if (amount <= 0m)
        {
            return target;
        }

        return base.Owner;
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

    /// <summary>盟友受到伤害时，召唤者获得 1 点技力。</summary>
    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != base.Owner)
        {
            return;
        }

        if (result.BlockedDamage + result.UnblockedDamage <= 0)
        {
            return;
        }

        Monsters.SummonVisuals.PlayHurt(base.Owner, !_hurtThisTurn);
        _hurtThisTurn = true;

        Player? owner = base.Owner.PetOwner;
        if (owner == null)
        {
            return;
        }

        await SecondaryResourceCmd.Gain(owner, Lime.LimeId, LimeGain);
    }

    /// <summary>盟友挨打后反击伤害来源。</summary>
    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (!base.Owner.IsAlive || command.Attacker == null || command.Attacker.Side != CombatSide.Enemy)
        {
            return;
        }

        decimal taken = command.Results
            .SelectMany(r => r)
            .Where(r => r.Receiver == base.Owner)
            .Sum(r => r.UnblockedDamage);

        if (taken <= 0m || !command.Attacker.IsAlive || base.Amount <= 0m)
        {
            return;
        }

        await CreatureCmd.Damage(choiceContext, command.Attacker, base.Amount, ValueProp.Unpowered, null, null);
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("LimeGain", LimeGain);
            return loc;
        }
    }
}

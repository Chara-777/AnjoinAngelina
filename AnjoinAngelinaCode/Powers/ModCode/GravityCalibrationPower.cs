using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using System.Linq;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 重力校准模块：造成未被格挡的伤害时给予目标 12 层缓慢；
/// 本回合没有打出攻击牌时，玩家回合结束全体获得 6 点格挡。
/// </summary>
[RegisterPower]
public sealed class GravityCalibrationPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    [SavedProperty]
    public int SlowAmount { get; set; } = 12;

    [SavedProperty]
    public int BlockAmount { get; set; } = 6;

    private bool _attackedThisTurn;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == base.Owner)
        {
            _attackedThisTurn = false;
        }

        await Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type == CardType.Attack)
        {
            _attackedThisTurn = true;
        }

        await Task.CompletedTask;
    }

    // 未被格挡的伤害 -> 12 层缓慢。
    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != base.Owner)
        {
            return;
        }

        foreach (DamageResult result in command.Results.SelectMany(r => r))
        {
            if (result.UnblockedDamage <= 0m || !result.Receiver.IsAlive)
            {
                continue;
            }

            await PowerCmd.Apply<SlowPower>(
                choiceContext, result.Receiver, SlowAmount, base.Owner, null);
        }
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || _attackedThisTurn)
        {
            return;
        }

        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        foreach (Player player in combatState.Players)
        {
            await CreatureCmd.GainBlock(player.Creature, BlockAmount, ValueProp.Unpowered, null);
        }
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("SlowAmount", SlowAmount);
            loc.Add("BlockAmount", BlockAmount);
            return loc;
        }
    }
}

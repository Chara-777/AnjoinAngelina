using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 反重力模块：本回合你施加过失衡时，下回合所有玩家各抽 2 张牌并获得 2 点能量。
/// </summary>
[RegisterPower]
public sealed class AntigravityModulePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 2),
        new CardsVar("Draw", 2),
    ];

    private bool _appliedThisTurn;

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        // 只看「自己施加的失衡」。
        if (power is AntigravityPower && amount > 0m && applier == base.Owner)
        {
            _appliedThisTurn = true;
        }

        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !base.Owner.IsAlive || !participants.Contains(base.Owner))
        {
            return;
        }

        if (!_appliedThisTurn)
        {
            return;
        }

        _appliedThisTurn = false;

        ICombatState? combatState = base.Owner.CombatState;
        if (combatState == null)
        {
            return;
        }

        foreach (Player player in combatState.Players)
        {
            if (!player.Creature.IsAlive)
            {
                continue;
            }

            await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, player.Creature,
                base.DynamicVars["Energy"].BaseValue, base.Owner, null);
            await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, player.Creature,
                base.DynamicVars["Draw"].BaseValue, base.Owner, null);
        }
    }
}

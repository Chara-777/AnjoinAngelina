using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 失控的源石：无法打出。在手时你施加的失衡 +2；
/// 回合结束时若仍在手，给予所有生物 10 点失衡，并使随机一个生物获得 1 层浮空。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class RunawayOriginium : ModCardTemplate
{
    private const int BaseEnergyCost = -1;
    private const CardType CardKind = CardType.Status;
    private const CardRarity CardRarityValue = CardRarity.Status;
    private const TargetType CardTarget = TargetType.None;
    private const bool ShowInCardLibrary = true;

    public override bool HasTurnEndInHandEffect => true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/RunawayOriginium.png");

    public RunawayOriginium() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 源石标签

    protected override HashSet<CardTag> CanonicalTags =>

    [

        MyTags.Originium,

    ];


    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AntigravityPower>(),
        HoverTipFactory.FromPower<FloatingPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Antigravity", 2m),
        new PowerVar<AntigravityPower>("Burst", 10m),
        new PowerVar<FloatingPower>("Floating", 1m),
    ];

    // 在手时：自己施加的失衡 +2。
    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver, decimal amount,
        Creature? target, CardModel? cardSource)
    {
        if (base.Pile?.Type == PileType.Hand
            && base.Owner?.Creature == giver
            && power is AntigravityPower
            && amount > 0m)
        {
            return base.DynamicVars["Antigravity"].BaseValue;
        }

        return 0m;
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        List<Creature> creatures = combatState.Creatures.Where(c => c.IsAlive).ToList();
        if (creatures.Count == 0)
        {
            return;
        }

        // 给予所有生物失衡。
        foreach (Creature creature in creatures)
        {
            await PowerCmd.Apply<AntigravityPower>(choiceContext, creature,
                base.DynamicVars["Burst"].BaseValue, base.Owner.Creature, this);
        }

        // 随机一个生物获得浮空。
        int index = base.Owner.RunState.Rng.CombatTargets.NextInt(creatures.Count);
        await PowerCmd.Apply<FloatingPower>(choiceContext, creatures[index],
            base.DynamicVars["Floating"].BaseValue, base.Owner.Creature, this);
    }
}

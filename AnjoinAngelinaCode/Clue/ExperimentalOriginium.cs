using AnjoinAngelina.AnjoinAngelinaCode.Clue;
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
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 实验性源石：无法打出。在手时你造成的失衡 +1；回合结束若在手中，受到 2 点伤害。
/// 累计触发 3 次后变为「失控的源石」。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class ExperimentalOriginium : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Status;
    private const CardRarity CardRarityValue = CardRarity.Status;
    private const TargetType CardTarget = TargetType.None;
    private const bool ShowInCardLibrary = true;

    private const int TransformThreshold = 3;

    public override bool HasTurnEndInHandEffect => true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/ExperimentalOriginium.png");

    public ExperimentalOriginium() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 源石标签

    protected override HashSet<CardTag> CanonicalTags =>

    [

        MyTags.Originium,

    ];


    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Antigravity", 1),
        new HpLossVar(2m),
        // 距离变为「失控的源石」还差几次触发（会随触发次数减少）。
        new DynamicVar("Transform", 3m),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AntigravityPower>(),
    ];

    // 被触发（回合结束自伤）的次数。
    private int _triggerCount;

    // 这张牌在手中时：自己造成的失衡 +1。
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

    // 打出后消耗（这张牌不再带「无法打出」）。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardCmd.Exhaust(choiceContext, this);
    }

    // 回合结束时如果还在手里，自己受到伤害；累计 3 次后变成失控的源石。
    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, null);

        _triggerCount++;
        base.DynamicVars["Transform"].BaseValue = Math.Max(0, TransformThreshold - _triggerCount);

        if (_triggerCount < TransformThreshold)
        {
            return;
        }

        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        // 变成失控的源石后直接进弃牌堆：不会留在手里触发的失控效果。
        CardModel runaway = combatState.CreateCard<RunawayOriginium>(base.Owner);
        await CardCmd.Transform(this, runaway);
        await CardPileCmd.Add(runaway, PileType.Discard);
    }
}

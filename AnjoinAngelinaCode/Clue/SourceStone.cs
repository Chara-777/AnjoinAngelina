using AnjoinAngelina.AnjoinAngelinaCode.Characters;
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
/// 源石：1 费，打出后消耗。
/// 在手牌中时，你打出的失衡牌失衡值 +1（升级 +2）。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class SourceStone : ModCardTemplate
{
    private const int BaseEnergyCost = 0;
    private const CardType CardKind = CardType.Status;
    private const CardRarity CardRarityValue = CardRarity.Status;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    private readonly List<CardModel> _buffedCards = new();

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/SourceStone.png");

    public SourceStone() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 源石标签

    protected override HashSet<CardTag> CanonicalTags =>

    [

        MyTags.Originium,

    ];


    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Retain,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Antigravity", 1m),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode.AntigravityPower>(),
        HoverTipFactory.FromPower<Powers.ModCode.AntigravityPower>(),
    ];

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (base.Pile.Type != PileType.Exhaust && side == CombatSide.Player)
        {
            await CardPileCmd.Add(this, PileType.Hand);
        }
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (base.Pile.Type == PileType.Hand && cardPlay.Card.Tags.Any(i => i == MyTags.Antigravity)
            && cardPlay.Card.DynamicVars.ContainsKey("AntigravityPower"))
        {
            _buffedCards.Add(cardPlay.Card);
            cardPlay.Card.DynamicVars["AntigravityPower"].BaseValue += base.DynamicVars["Antigravity"].BaseValue;
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (CardModel card in _buffedCards)
        {
            card.DynamicVars["AntigravityPower"].BaseValue -= base.DynamicVars["Antigravity"].BaseValue;
        }

        _buffedCards.Clear();
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Antigravity"].UpgradeValueBy(1m);
    }
}

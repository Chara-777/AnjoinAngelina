using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 莱茵生命：回复 10 点生命，并将手牌中的「实验性源石」全部变为「源石」。
/// </summary>
[RegisterCard(typeof(ClueCardPool))]
public class ClueOne : ModCardTemplate
{
    private const int BaseEnergyCost = 0;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Ancient;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png",
        FramePath: $"{Entry.ResPath}/images/cards/Blank.png",
        PortraitBorderPath: $"{Entry.ResPath}/images/cards/Blank.png",
        BannerTexturePath: $"{Entry.ResPath}/images/cards/Blank.png",
        AncientBorderPath: $"{Entry.ResPath}/images/cards/Blank.png",
        AncientTextBgPath: $"{Entry.ResPath}/images/cards/Blank.png",
        AncientBannerPath: $"{Entry.ResPath}/images/cards/Blank.png",
        VisualStyle: CardVisualStyle.Ancient,
        OverlayScenePath: "");

    public ClueOne() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<ExperimentalOriginium>(),
        HoverTipFactory.FromCard<SourceStone>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar(10m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Heal(base.Owner.Creature, base.DynamicVars.Heal.BaseValue);

        // 把手牌中的实验性源石全部变成源石。
        List<CardModel> hand = PileType.Hand.GetPile(base.Owner).Cards
            .Where(c => c is ExperimentalOriginium)
            .ToList();

        foreach (CardModel old in hand)
        {
            CardModel stone = base.CombatState.CreateCard<SourceStone>(base.Owner);
            if (old.IsUpgraded)
            {
                CardCmd.Upgrade(stone);
            }

            await CardCmd.Transform(old, stone);
        }
    }
}

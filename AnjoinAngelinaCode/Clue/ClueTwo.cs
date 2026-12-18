using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

[RegisterCard(typeof(ClueCardPool))]
public class ClueTwo : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Ancient;
    // 目标类型。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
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

    public ClueTwo() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<DeliverNow>(),
        HoverTipFactory.FromCard<AskForHelp>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GoldVar("GoldCost", 10),
    ];

    // 参考线索三：从两张子卡里选一张，然后直接执行对应效果。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> options =
        [
            base.CombatState.CreateCard<DeliverNow>(base.Owner),
            base.CombatState.CreateCard<AskForHelp>(base.Owner),
        ];

        CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(
            choiceContext, options, base.Owner, canSkip: false);

        if (chosen == null)
        {
            return;
        }

        if (chosen is DeliverNow)
        {
            await DeliverNow.DeliverAll(choiceContext, base.Owner);
        }
        else
        {
            await AskForHelp.CallForHelp(choiceContext, base.Owner, base.DynamicVars["GoldCost"].BaseValue);
        }
    }
}

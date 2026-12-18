using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 线索六·喀兰贸易：从手牌里选一张，寄送给你指定的玩家。
/// </summary>
[RegisterCard(typeof(ClueCardPool))]
public class ClueSix : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Ancient;
    // 目标类型：任意玩家。
    private const TargetType CardTarget = TargetType.AnyPlayer;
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

    public ClueSix() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<SendPower>(),
    ];

    protected override HashSet<CardTag> CanonicalTags =>
    [
        MyTags.Send,
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 默认寄给自己；选中了队友时，先让玩家确认「选择自己 / 坚持选择」。
        Player target = base.Owner;
        Creature? picked = cardPlay.Target;
        if (picked != null && picked != base.Owner.Creature && picked.IsPlayer && picked.Player != null)
        {
            List<CardModel> options =
            [
                base.CombatState.CreateCard<Myself>(base.Owner),
                base.CombatState.CreateCard<Others>(base.Owner),
            ];

            CardModel? choice = await CardSelectCmd.FromChooseACardScreen(
                choiceContext, options, base.Owner, canSkip: false);

            if (choice != null && choice != options[0])
            {
                target = picked.Player;
            }
        }

        int handCount = base.Owner.PlayerCombatState.Hand.Cards.Count;
        if (handCount == 0)
        {
            return;
        }

        // 把寄送 Power 挂到收件人身上，这样牌会在收件人回合开始时送达。
        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, target.Creature, 1m, base.Owner.Creature, this);

        if (send == null)
        {
            return;
        }

        // 受寄送上限限制：可选数量不能超过剩余容量。
        int max = Math.Min(handCount, send.RemainingCapacity);
        if (max <= 0)
        {
            return;
        }

        // 从手牌中任意选择数量（0 ~ 剩余容量）。
        IEnumerable<CardModel> chosen = await CardSelectCmd.FromHand(
            choiceContext,
            base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, max),
            null,
            this);

        List<CardModel> cards = chosen.ToList();
        if (cards.Count == 0)
        {
            return;
        }

        foreach (CardModel card in cards)
        {
            await send.SetSelectedCard(choiceContext, card);
        }
    }
}

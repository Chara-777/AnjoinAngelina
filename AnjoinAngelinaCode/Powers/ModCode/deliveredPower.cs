using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/*
 * deliveredPower为被送达时触发的逻辑
 * 同时作为被检测是否有送达的继承
 */
public abstract class deliveredPower : ModCardTemplate
{
    protected deliveredPower(int baseCost, CardType type, CardRarity rarity, TargetType target,
        bool showInCardLibrary = true) :
        base(baseCost, type, rarity, target, showInCardLibrary)
    {
    }

    /// <summary>这张牌被送达给了哪位玩家（多人时可能不是拥有者）。</summary>
    public Player? Recipient { get; private set; }

    // 新生成/变化出来的牌第一次进入战斗牌堆时，不应当把这次「入堆」当成送达。
    // Transform 会以旧牌堆类型（如 Hand）回调 AfterCardChangedPiles，单靠 None/Draw 判断拦不住。
    private bool _enteredCombatAsNewCard;

    // 「送达」作为关键词显示在卡面与悬浮提示里。
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        AnjoinAngelina.AnjoinAngelinaCode.Keywords.ModKeywords.Delivered,
    ];

    /// <summary>
    /// 牌以「除抽牌以外」的方式进入手牌时调用（生成、回手、给别人等）。
    /// 抽牌不会走这里，所以不会触发送达。
    /// </summary>
    public static async Task NotifyEnteredHand(PlayerChoiceContext choiceContext, CardModel card, Player player)
    {
        if (card is deliveredPower delivered)
        {
            await delivered.Ifdelivered(delivered, choiceContext, player);
        }
    }

    public async Task Ifdelivered(deliveredPower deliverer, PlayerChoiceContext choiceContext, Player recipient)
    {
        deliverer.Recipient = recipient;
        await deliverer.OnDelivered(choiceContext);
    }

    protected abstract Task OnDelivered(PlayerChoiceContext choiceContext);

    /// <summary>生成、变化、抽牌都不算送达；只有之后真正转入手牌时才触发送达。</summary>
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this)
        {
            _enteredCombatAsNewCard = true;
        }

        return Task.CompletedTask;
    }

    /// <summary>除抽牌、生成、变化外，任何方式进入手牌时触发送达。</summary>
    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card != this)
        {
            return;
        }

        // 这次入堆是刚生成/变化出来的新牌，不触发送达；同时清除标记，后续真正送达仍可触发。
        bool justEnteredCombat = _enteredCombatAsNewCard;
        _enteredCombatAsNewCard = false;

        if (Pile?.Type != PileType.Hand
            || justEnteredCombat
            || oldPileType == PileType.Draw || oldPileType == PileType.None)
        {
            return;
        }

        if (Owner is Player owner)
        {
            await Ifdelivered(this, new ThrowingPlayerChoiceContext(), owner);
        }
    }
}
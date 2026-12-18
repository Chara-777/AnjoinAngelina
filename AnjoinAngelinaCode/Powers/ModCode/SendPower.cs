using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Cards;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/*
 * SendPowers为将卡片送出的逻辑
 */
[RegisterPower]
public sealed class SendPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
    
    
    
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png"
    );
    // 用于存储被寄出的卡片
    private List<CardModel> cardModel = new List<CardModel>();

    /// <summary>基础寄送上限。</summary>
    public const int BaseSendCapacity = 5;

    /// <summary>当前寄送上限：基础 5 + 邮袋扩容层数（基础 +3、升级 +5）。</summary>
    public int SendCapacity =>
        !IsMutable
            ? BaseSendCapacity
            : BaseSendCapacity + (int)(base.Owner.GetPower<MailbagExpansionPower>()?.Amount ?? 0);

    /// <summary>当前寄送队列数量。</summary>
    public int SendCount => cardModel.Count;

    /// <summary>寄送队列是否还能再加入一张牌。</summary>
    public bool HasSendSpace => cardModel.Count < SendCapacity;

    /// <summary>剩余可寄送数量。</summary>
    public int RemainingCapacity => Math.Max(0, SendCapacity - cardModel.Count);

    // 存档时把队列写成 SerializableCard；读档后据此重建，避免「退出重进后队列消失、牌卡在消耗堆」。
    
    // 进入战斗时重置寄送队列。
    // 读档/重进战斗时，能力上的队列会带着上一场（或上次存档）的卡牌实例，
    // 这些实例已经不在当前 CombatState 里，之后送达/清洗手牌就会报错甚至卡死。
    public override Task BeforeCombatStart()
    {
        cardModel.Clear();
        NotifySendCountChanged();
        return Task.CompletedTask;
    }

    // 能力被复制到不同玩家身上时，必须各自持有独立的队列。
    // 否则多个玩家会共用同一个 List，寄出的牌会全进第一个获得该能力的人的队列。
    protected override void AfterCloned()
    {
        base.AfterCloned();
        cardModel = new List<CardModel>();
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
    ];

    /// <summary>悬浮提示里显示当前寄送队列中的牌名。</summary>
    public override LocString Description
    {
        get
        {
            LocString description = new LocString("powers", Id.Entry + ".description");
            description.Add("SendCount", (decimal)cardModel.Count);
            description.Add("SendCap", (decimal)SendCapacity);
            string names = cardModel.Count == 0
                ? "无"
                : string.Join("、", cardModel.Select(c => c.Title));
            description.Add("SendCards", names);
            return description;
        }
    }
    // 玩家方回合正式开始时，返回所有寄出的卡片。
    //
    // 用 AfterSideTurnStart 而不是 AfterPlayerTurnStart：
    // 原版把「回合开始给格挡/抽牌」这类效果放在这个钩子里（例如 DiamondDiadem），
    // 它在所有玩家的 SetupPlayerTurn（起手抽牌）完成之后才触发，状态是稳定的。
    // 放在 AfterPlayerTurnStart 里会撞上抽牌流程尚未结束的窗口，
    // 送达卡一旦触发获得格挡/抽牌，就会在 Hook 遍历时抛 NullReferenceException。
    public override async Task AfterSideTurnStart(CombatSide combatSide, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (combatSide != CombatSide.Player || !base.Owner.IsAlive)
        {
            return;
        }

        if (base.Owner.Player is not { } player || !participants.Contains(base.Owner))
        {
            return;
        }

        await Deliverimmediately(new ThrowingPlayerChoiceContext(), player);
    }

    /// <summary>寄送队列数量变化后，刷新手牌里「紧急护送」的显示。</summary>
    private void NotifySendCountChanged()
    {
        if (base.Owner.Player is Player player)
        {
            AnjoinAngelina.AnjoinAngelinaCode.Cards.EmergencyEscort.RefreshAll(player);
        }
    }

    public List<CardModel> GetSelectedCard()
    {
        return cardModel;
    }

    /// <summary>战斗结束时清空队列，未送达的牌不带到下一场战斗。</summary>
    public override Task AfterCombatEnd(MegaCrit.Sts2.Core.Rooms.CombatRoom room)
    {
        cardModel.Clear();
        NotifySendCountChanged();
        return Task.CompletedTask;
    }

    /// <summary>能力被施加时也清理一次，避免跨战斗残留。</summary>
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        SanitizeQueue();
        return Task.CompletedTask;
    }

    /// <summary>
    /// 只保留当前战斗里的卡：跨战斗残留（换战斗/重开）的旧实例直接丢弃，避免「上一把的牌」被送达。
    /// </summary>
    private void SanitizeQueue()
    {
        ICombatState? combatState = base.Owner.CombatState;
        if (combatState == null)
        {
            cardModel.Clear();
            return;
        }

        cardModel.RemoveAll(c => c == null || !combatState.ContainsCard(c));
    }
    
    //用于设置被寄出的卡片存储到list中然后消耗
    public async Task<bool> SetSelectedCard(PlayerChoiceContext choiceContext, CardModel card)
    {
        // 寄送队列已满：本次寄送不生效，牌不会被消耗。
        if (card is not IReturnsToHandWhenSent && !HasSendSpace)
        {
            return false;
        }

        // 加固：队列里绝不放「不在当前 CombatState」的卡。
        // 一旦放进去，送达时进手牌、回合结束 FlushPlayerHand 就会崩。
        ICombatState? combatState = base.Owner.CombatState;
        if (combatState != null && !combatState.ContainsCard(card))
        {
            if (base.Owner.Player is Player owner)
            {
                CardModel canonical = card.CanonicalInstance ?? card;
                card = combatState.CreateCard(canonical, owner);
            }
        }

        await CardCmd.Exhaust(choiceContext, card);

        // 被寄送时立刻回到手牌的特殊卡：不进寄送队列。
        if (card is IReturnsToHandWhenSent)
        {
            // 「回到手牌」也算一次送达（但抽牌不算），所以这里补触发一次送达效果。
            await CardPileCmd.Add(card, PileType.Hand);

            return true;
        }

        if (!cardModel.Contains(card))
        {
            cardModel.Add(card);
            NotifySendCountChanged();
        }

        // 寄送事件：快递协议 / 包裹追踪 / 时间邮局 / 邮戳烙印
        if (base.Owner.Player is Player sender)
        {
            await SendEvents.OnCardSent(choiceContext, this, sender, card);
        }

        // 卡牌自身的「被寄送」效果（例如两份快递：伤害成长）。
        if (card is IOnSentCard onSent)
        {
            await onSent.OnSent(choiceContext);
        }

        return true;
    }

    /// <summary>只把牌放进寄送队列（调用方需自行处理消耗/登记）。</summary>
    public async Task AddToQueue(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (!HasSendSpace)
        {
            return;
        }

        if (!cardModel.Contains(card))
        {
            cardModel.Add(card);
            NotifySendCountChanged();
            await NotifyParcelTracking(choiceContext);
        }
    }

    /// <summary>静默加入寄送队列（不触发其余寄送事件，用于复制等二次入队）。</summary>
    public async Task AddToQueueSilently(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (!HasSendSpace)
        {
            return;
        }

        await CardCmd.Exhaust(choiceContext, card);
        cardModel.Add(card);
        NotifySendCountChanged();
        await NotifyParcelTracking(choiceContext);
    }

    /// <summary>包裹追踪按实际进入寄送队列的牌数计数。</summary>
    private async Task NotifyParcelTracking(PlayerChoiceContext choiceContext)
    {
        if (base.Owner.Player is Player sender &&
            sender.Creature.GetPower<ParcelTrackingPower>() is { } tracking)
        {
            await tracking.OnCardSent(choiceContext);
        }
    }

    /// <summary>立即送达队列中的一张牌。</summary>
    /// <summary>
    /// 安全地把牌放进手牌：队列里的旧实例可能已经不在当前 CombatState 里
    /// （例如跨回合被消耗/能力牌结算后），直接 Add 会在回合结束 FlushPlayerHand 时炸。
    /// </summary>
    private async Task<CardModel> AddToHandSafe(PlayerChoiceContext choiceContext, Player player, CardModel card)
    {
        ICombatState? combatState = base.Owner.CombatState;
        if (combatState != null && !combatState.ContainsCard(card))
        {
            CardModel canonical = card.CanonicalInstance ?? card;
            CardModel fresh = combatState.CreateCard(canonical, player);
            await CardPileCmd.AddGeneratedCardToCombat(fresh, PileType.Hand, player);
            // 新生成的牌没有旧牌堆，AfterCardChangedPiles 会按「生成」跳过送达；这里补一次。
            await Delivered(choiceContext, player, fresh);
            return fresh;
        }

        // 牌可能是「寄出者」的：送达时要转移给收件人，否则会回到寄出者手里。
        if (card.Owner != player)
        {
            // 不能只用 GiveToAnotherPlayer：牌在消耗堆里没有节点，那个方法会跳过视觉，
            // 收件人那边就一直看不到这张牌。这里先转移归属，再走正常的加牌流程（会生成卡牌节点）。
            card.RemoveFromCurrentPile(silent: true);
            card.GiveToAnotherPlayer(player);
            await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom, null);
            // 移除旧牌堆后 Add 的旧牌堆为空，同样补一次送达。
            await Delivered(choiceContext, player, card);
            return card;
        }

        PileType oldPile = card.Pile?.Type ?? PileType.None;
        await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom, null);
        if (oldPile == PileType.None)
        {
            await Delivered(choiceContext, player, card);
        }
        return card;
    }

    public async Task<bool> DeliverOne(PlayerChoiceContext choiceContext, Player player)
    {
        SanitizeQueue();

        CardModel? card = cardModel.FirstOrDefault();
        if (card == null)
        {
            return false;
        }

        cardModel.Remove(card);
        NotifySendCountChanged();
        card = await AddToHandSafe(choiceContext, player, card);
        return true;
    }

    /// <summary>用一张新牌替换寄送队列中的旧牌。</summary>
    public void ReplaceInQueue(CardModel oldCard, CardModel newCard)
    {
        int index = cardModel.IndexOf(oldCard);

        if (index >= 0)
        {
            cardModel[index] = newCard;
        }
        else if (!cardModel.Contains(newCard) && HasSendSpace)
        {
            cardModel.Add(newCard);
        }

        NotifySendCountChanged();
    }

    /// <summary>把一张牌移出寄送队列（不再送达）。</summary>
    public void RemoveFromQueue(CardModel card)
    {
        cardModel.Remove(card);
        NotifySendCountChanged();
    }

    public async Task Delivered(PlayerChoiceContext choiceContext, Player player, CardModel cardModel)
    {
        if (typeof(deliveredPower).IsInstanceOfType(cardModel))
        {
            deliveredPower delivered = (deliveredPower)cardModel;
            await delivered.Ifdelivered(delivered, choiceContext, player);
        }
    }
    
    public async Task Deliverimmediately(PlayerChoiceContext choiceContext,Player player)
    {
        SanitizeQueue();

        if (player == base.Owner.Player)
        {
            for (var i = 0; i < cardModel.Count; i++)
            {
                if (cardModel[i] != null)
                {
                    //将卡片放入delivered中检测是否有送达效果
                    cardModel[i] = await AddToHandSafe(choiceContext, player, cardModel[i]);
                }
            }
            //清理list用于存储卡片的数组
            cardModel.Clear();
            NotifySendCountChanged();
            //清除buff
            //await PowerCmd.Remove(this);
        }
    }
}
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 被寄送出去时触发的卡牌效果（进入寄送队列的那一刻）。
/// </summary>
public interface IOnSentCard
{
    Task OnSent(PlayerChoiceContext choiceContext);
}

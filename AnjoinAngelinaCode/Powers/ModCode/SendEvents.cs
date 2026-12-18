using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>寄送事件分发：SendPower 成功把牌放进队列后调用。</summary>
public static class SendEvents
{
    public static async Task OnCardSent(PlayerChoiceContext choiceContext, SendPower send, Player player, CardModel card)
    {
        if (player.Creature.GetPower<DeliveryProtocolPower>() is { } protocol)
        {
            await protocol.OnCardSent(choiceContext);
        }

        if (player.Creature.GetPower<ParcelTrackingPower>() is { } tracking)
        {
            await tracking.OnCardSent(choiceContext);
        }

        if (player.Creature.GetPower<TimePostOfficePower>() is { } time)
        {
            await time.OnCardSent(choiceContext, send, card);
        }

        if (player.Creature.GetPower<MessengerAccidentPower>() is { } accident)
        {
            await accident.OnCardSent(choiceContext, player);
        }

        if (player.Creature.GetPower<PostmarkBrandPower>() is { } brand)
        {
            await brand.OnCardSent(choiceContext);
        }
    }
}

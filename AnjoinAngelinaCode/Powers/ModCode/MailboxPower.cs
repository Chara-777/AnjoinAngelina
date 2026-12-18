using AnjoinAngelina.AnjoinAngelinaCode.Cards;
using AnjoinAngelina.AnjoinAngelinaCode.Send;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>邮箱：让「信件」可以打出（费用 0）。</summary>
[RegisterPower]
public sealed class MailboxPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (base.Owner.Player is Player player && player.PlayerCombatState != null)
        {
            foreach (CardPile pile in player.PlayerCombatState.AllPiles)
            {
                foreach (CardModel card in pile.Cards)
                {
                    MakePlayable(card);
                }
            }
        }

        return Task.CompletedTask;
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        MakePlayable(card);
        return Task.CompletedTask;
    }

    private static void MakePlayable(CardModel card)
    {
        if (card is not Letters)
        {
            return;
        }

        card.RemoveKeyword(CardKeyword.Unplayable);
    }
}

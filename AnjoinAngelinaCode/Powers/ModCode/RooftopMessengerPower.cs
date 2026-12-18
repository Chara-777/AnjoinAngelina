using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using System.Linq;
using AnjoinAngelina.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.AnjoinAngelinaCode.Send;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>行走于屋顶的信使：自身每失去一层飞行，获得 1 点力量。</summary>
[RegisterPower]
public sealed class RooftopMessengerPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    [SavedProperty]
    public int FlyingStep { get; set; } = 1;

    [SavedProperty]
    public int StrengthAmount { get; set; } = 1;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power is not FlyingPower || power.Owner != base.Owner || amount >= 0)
        {
            return;
        }

        int step = Math.Max(1, FlyingStep);
        int lost = (int)(-amount / step);
        if (lost <= 0)
        {
            return;
        }

        await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner, lost * StrengthAmount, base.Owner, null);
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("FlyingStep", FlyingStep);
            loc.Add("StrengthAmount", StrengthAmount);
            return loc;
        }
    }
}

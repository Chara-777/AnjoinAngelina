using MegaCrit.Sts2.Core.Localization;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>邮戳烙印：每寄送 3 次获得 1 点能量。</summary>
[RegisterPower]
public sealed class PostmarkBrandPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    [SavedProperty]
    public int Threshold { get; set; } = 3;

    [SavedProperty]
    public int EnergyGain { get; set; } = 1;

    private int _count;

    [SavedProperty]
    public int Count
    {
        get => _count;
        set => _count = value;
    }

    public async Task OnCardSent(PlayerChoiceContext choiceContext)
    {
        _count++;

        if (_count % Math.Max(1, Threshold) != 0)
        {
            return;
        }

        Player? player = base.Owner.Player;
        if (player == null)
        {
            return;
        }

        await PlayerCmd.GainEnergy(EnergyGain, player);
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("Threshold", Threshold);
            loc.Add("EnergyGain", EnergyGain);
            return loc;
        }
    }
}

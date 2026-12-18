using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>包裹追踪：每寄送 2 张牌，抽等同层数的牌。</summary>
[RegisterPower]
public sealed class ParcelTrackingPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    [SavedProperty]
    public int Threshold { get; set; } = 2;

    private int _sendsSinceDraw;

    public async Task OnCardSent(PlayerChoiceContext choiceContext)
    {
        Player? player = base.Owner.Player;
        if (player == null || base.Amount <= 0)
        {
            return;
        }

        _sendsSinceDraw++;
        if (_sendsSinceDraw < Math.Max(1, Threshold))
        {
            return;
        }

        _sendsSinceDraw = 0;
        await CardPileCmd.Draw(choiceContext, base.Amount, player);
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("Threshold", Threshold);
            return loc;
        }
    }
}

using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>支援补给站：每个回合开始时额外获得等同层数的技力。</summary>
[RegisterPower]
public sealed class SupportSupplyStationPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/SupportSupplyStation.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/SupportSupplyStation.png");

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != base.Owner || !base.Owner.IsAlive)
        {
            return;
        }

        await SecondaryResourceCmd.Gain(player, Lime.LimeId, base.Amount);
    }
}

using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>包裹追踪：每寄送 2 张牌抽 1(2) 张牌。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class ParcelTracking : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Power;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardPower.png",
        OverlayScenePath: "");

    public ParcelTracking() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ParcelTrackingPower>("ParcelTrackingPower", 1m),
        new CardsVar("Threshold", 2),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>

    [


    ];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        ParcelTrackingPower? power = await PowerCmd.Apply<ParcelTrackingPower>(
            choiceContext, base.Owner.Creature, base.DynamicVars["ParcelTrackingPower"].BaseValue, base.Owner.Creature, this);
        if (power != null)
        {
            power.Threshold = base.DynamicVars["Threshold"].IntValue;
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["ParcelTrackingPower"].UpgradeValueBy(1m);
    }
}

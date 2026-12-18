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

/// <summary>邮戳烙印：每寄送 3 次获得 1 点能量。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class PostmarkBrand : ModCardTemplate
{
    private const int BaseEnergyCost = 2;
    private const CardType CardKind = CardType.Power;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardPower.png",
        OverlayScenePath: "");

    public PostmarkBrand() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 1),
        new CardsVar("Threshold", 3),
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

        PostmarkBrandPower? power = await PowerCmd.Apply<PostmarkBrandPower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
        if (power != null)
        {
            power.Threshold = base.DynamicVars["Threshold"].IntValue;
            power.EnergyGain = (int)base.DynamicVars["Energy"].BaseValue;
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

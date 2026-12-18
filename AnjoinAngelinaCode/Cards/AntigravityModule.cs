using AnjoinAngelina.AnjoinAngelinaCode.Cards;
using AnjoinAngelina.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Send;
using AnjoinAngelina.AnjoinAngelinaCode.Send.Replies;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>反重力模块（能力）：本回合你施加过失衡时，下回合所有玩家各抽 2 张牌并获得 2 点能量。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class AntigravityModule : ModCardTemplate
{
    private const int BaseEnergyCost = 0;
    private const CardType CardKind = CardType.Power;
    private const CardRarity CardRarityValue = CardRarity.Rare;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardPower.png",
        OverlayScenePath: "");

    public AntigravityModule() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode.AntigravityPower>(),
        HoverTipFactory.FromPower<AntigravityModulePower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 2),
        new CardsVar("Draw", 2),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 挂上持续能力：本回合施加过失衡 → 下回合全队抽牌 + 回能。
        await PowerCmd.Apply<AntigravityModulePower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Energy"].UpgradeValueBy(1);
    }
}

using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 速充模式：1(0) 费，本次战斗中每当你造成伤害时，对敌人施加等量失衡。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class GravityMode : ModCardTemplate
{
    // 额外资源消耗（技力），按 xlsx 设计表。
    private const int LimeCost = 12;

    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Power;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Rare;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardPower.png");

    public GravityMode() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
        this.SecondaryCosts().Set(Lime.LimeId, LimeCost);
    }

    protected override HashSet<CardTag> CanonicalTags => [
        MyTags.Antigravity,
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AntigravityPower>(),
        HoverTipFactory.FromPower<GravityModePower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<GravityModePower>("GravityModePower", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<GravityModePower>(
            choiceContext, base.Owner.Creature,
            base.DynamicVars["GravityModePower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}

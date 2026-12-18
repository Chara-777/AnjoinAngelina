using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 珊瑚红色唇彩：无法打出；被送达时获得 2(3) 点敏捷。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class CoralLipstick : deliveredPower
{
    private const int BaseEnergyCost = -1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public CoralLipstick() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable,
        AnjoinAngelina.AnjoinAngelinaCode.Keywords.ModKeywords.Delivered,
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<DexterityPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<DexterityPower>("Dexterity", 3m),
    ];

    protected override async Task OnDelivered(PlayerChoiceContext choiceContext)
    {
        Player recipient = Recipient ?? base.Owner;
        await PowerCmd.Apply<DexterityPower>(
            choiceContext, recipient.Creature, base.DynamicVars["Dexterity"].BaseValue, recipient.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Dexterity"].UpgradeValueBy(1m);
    }
}

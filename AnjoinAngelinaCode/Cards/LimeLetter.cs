using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 酸橙色信笺：无法打出；被寄送时立刻回到手牌；
/// 被送达时获得 5(7) 点格挡与 7(12) 点活力。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public sealed class LimeLetter : deliveredPower, IReturnsToHandWhenSent
{
    // 基础耗能。
    private const int BaseEnergyCost = 0;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度（先古）。
    private const CardRarity CardRarityValue = CardRarity.Ancient;
    // 目标类型。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    // 有格挡数值，卡面会正确显示格挡图标。
    public override bool GainsBlock => true;

    public LimeLetter() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/LimeLetter.png");

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable,
        AnjoinAngelina.AnjoinAngelinaCode.Keywords.ModKeywords.Delivered,
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<VigorPower>(),
    ];

    protected override HashSet<CardTag> CanonicalTags => new() { CardTag.None };

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(5m, ValueProp.Move),
        new PowerVar<VigorPower>("Vigor", 7m),
    ];

    // 升级：格挡 5→7，活力 7→12。
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
        DynamicVars["Vigor"].UpgradeValueBy(5m);
    }

    // 被「送达」时触发（SendPower.Deliverimmediately -> OnDelivered）。
    protected override async Task OnDelivered(PlayerChoiceContext choiceContext)
    {
        Player recipient = Recipient ?? base.Owner;
        await CreatureCmd.GainBlock(recipient.Creature, DynamicVars.Block, null);
        await PowerCmd.Apply<VigorPower>(
            choiceContext,
            recipient.Creature,
            DynamicVars["Vigor"].BaseValue,
            recipient.Creature,
            this);
    }
}

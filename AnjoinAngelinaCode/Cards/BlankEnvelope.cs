using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

// 防御牌和打击一样注册到角色卡池（不再作为初始卡加入卡组）。
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public sealed class BlankEnvelope : deliveredPower
{
    // 基础耗能。
    private const int BaseEnergyCost = 0;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    
    public override bool GainsBlock => true;
    
    public BlankEnvelope() : base(BaseEnergyCost, CardKind,CardRarityValue,CardTarget,ShowInCardLibrary)
    {
    }
    //添加描述
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        //HoverTipFactory.FromCard<SendPower>(),
        //HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];
    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 AnjoinAngelina/images/cards/blankEnvelope.png。
    public override CardAssetProfile AssetProfile => new(PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");
    //给卡片不添加标签
    protected override HashSet<CardTag> CanonicalTags => new() { CardTag.None };
    // 卡牌基础数值。
    // BlockVar 会绑定到本地化里的 {Block:diff()}，升级时文本会自动显示差值。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(5m, ValueProp.Move),
    ];
    //打出时的逻辑
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
    // 升级后的效果逻辑。
    protected override void OnUpgrade()
    {
        /*
        无，None,
        消耗，Exhaust,
        虚无，Ethereal,
        固有，Innate,
        无法打出，Unplayable,
        保留，Retain,
        奇巧，Sly,
        永恒，Eternal,
        */
        //升级添加标签（虚无保留等）使用AddKeyword
        AddKeyword(CardKeyword.Retain);
        DynamicVars.Block.UpgradeValueBy(2m);
    }

    protected override async Task OnDelivered(PlayerChoiceContext choiceContext)
    {
        Player recipient = Recipient ?? base.Owner;
        await CreatureCmd.GainBlock(recipient.Creature, DynamicVars.Block, null);
    }
}
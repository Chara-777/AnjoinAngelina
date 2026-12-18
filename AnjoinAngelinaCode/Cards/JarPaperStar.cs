using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class JarPaperStar : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    private decimal _extraDamageFromPlays;
    private decimal ExtraDamageFromPlays
    {
        get
        {
            return _extraDamageFromPlays;
        }
        set
        {
            AssertMutable();
            _extraDamageFromPlays = value;
        }
    }
    
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/JarPaperStar.png");
    
    public JarPaperStar() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
    ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => 
    [
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        //设置反重力的数值
        SecondaryResourceVars.For("Lime", Lime.LimeId, 1),
        new CardsVar(1)
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await SecondaryResourceCmd.Gain(base.Owner, Lime.LimeId, base.DynamicVars["Lime"].IntValue);
        base.DynamicVars["Lime"].BaseValue += base.DynamicVars.Cards.BaseValue;
        ExtraDamageFromPlays += base.DynamicVars.Cards.BaseValue;
    }
    protected override void OnUpgrade()
    {
        base.DynamicVars["Lime"].UpgradeValueBy(1);
    }
    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        base.DynamicVars["Lime"].BaseValue+=ExtraDamageFromPlays;
    }
}
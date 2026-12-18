using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class ParticleMode : ModCardTemplate
{
    // 额外资源消耗（技力），按 xlsx 设计表。
    private const int LimeCost = 6;

    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Attack;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Rare;
    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.AnyEnemy;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/ParticleMode.png");
    
    public ParticleMode() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
        this.SecondaryCosts().Set(Lime.LimeId, LimeCost);
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<AntigravityPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        // 攻击类卡牌但本身不造成伤害：补 0 值 DamageVar，避免随机数预测类 mod 模拟攻击时取不到伤害。
        new DamageVar(0m, ValueProp.Move),

        //设置反重力的数值
        new PowerVar<AntigravityPower>("AntigravityPower",1m),
        new HitCountVar(18)
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        for (int i = 0; i < base.DynamicVars.HitCount.IntValue; i++)
        {
            await PowerCmd.Apply<AntigravityPower>(choiceContext,cardPlay.Target, 
                base.DynamicVars["AntigravityPower"].BaseValue, base.Owner.Creature, this);
        }
    }
    protected override void OnUpgrade()
    {
        base.DynamicVars["AntigravityPower"].UpgradeValueBy(1m);
    }
}
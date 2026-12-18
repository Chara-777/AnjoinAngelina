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
public class GravityCustomization : ModCardTemplate
{
    // 额外资源消耗（技力），按 xlsx 设计表。
    private const int LimeCost = 9;

    // 基础耗能。
    private const int BaseEnergyCost = 2;
    // 卡牌类型。
    private const CardType CardKind = CardType.Attack;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Rare;
    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.AllEnemies;

    private const bool ShowInCardLibrary = true;
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/GravityCustomization.png");
    
    public GravityCustomization() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
        this.SecondaryCosts().Set(Lime.LimeId, LimeCost);
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => 
    [
        HoverTipFactory.FromPower<FloatingPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7m, ValueProp.Move),
        new HitCountVar(5),
        new PowerVar<FloatingPower>("FloatingPower",1)
        //设置反重力的数值
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .WithHitCount(base.DynamicVars.HitCount.IntValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        foreach (var floating in base.CombatState?.HittableEnemies)
        {
            FloatingPower? floatingPower = floating.GetPower<FloatingPower>();
            if (floatingPower == null)
            {
                // 没有浮空 -> 施加浮空。
                await PowerCmd.Apply<FloatingPower>(choiceContext, floating,
                    base.DynamicVars["FloatingPower"].BaseValue, base.Owner.Creature, this, true);
                continue;
            }

            if (floatingPower.Amount != 0)
            {
                // 已有浮空 -> 使其失去浮空。
                await PowerCmd.ModifyAmount(choiceContext, floatingPower, -floatingPower.Amount, floating, this, false);
            }
            else
            {
                await PowerCmd.Apply<FloatingPower>(choiceContext, floating,
                    base.DynamicVars["FloatingPower"].BaseValue, base.Owner.Creature, this, true);
            }
        }
    }
}
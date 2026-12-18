using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

//此类为飞行 主要用于给玩家使用 为玩家提供50%的减少承受伤害
[RegisterPower]
public class FlyingPower : ModPowerTemplate
{
    private const string Flyingtest = "Flyingplay";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png"
    );
    
    //声明变量（0.5=减半）
    //Flyingplay为玩家的减伤数量
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DynamicVar("Flyingplay", 0.5m),
    ];
    //收到的伤害减半
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack())
        {
            return 1m;
        }
        //如果收到伤害的目标是这个能力的对象收到的伤害减半
        if (target == base.Owner)
        {
            return base.DynamicVars["Flyingplay"].BaseValue;
        }
        return 1m;
    }
    //回合结束时
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        //如果是敌人的回合结束时降低一层飞行
        if (side == CombatSide.Enemy)
        {
            await PowerCmd.TickDownDuration(this);
        }
    }
    //挨打时降低一层飞行
    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        //如果被攻击的目标不是持有飞行的则不再处理
        //如果持有的飞行归零则不再处理
        //如果攻击的伤害为0则不再处理
        //如果使用攻击的生物是自己则不再处理
        if (target != base.Owner || base.Amount <= 0 || result.UnblockedDamage == 0 || dealer==base.Owner)
        {
            return Task.CompletedTask;
        }
        return PowerCmd.TickDownDuration(this);
    }
}
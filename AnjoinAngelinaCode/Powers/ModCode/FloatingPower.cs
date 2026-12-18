using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

//此类为浮空 主要用于给敌人使用 减少50%收到和造成伤害如果玩家有飞行则造成伤害为原本伤害
[RegisterPower]
public class FloatingPower : ModPowerTemplate
{
    private const string Flying = "Floating";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    //声明变量（0.5=减半）
    //Amount为易伤层数
    //Flying为飞行 降低对方伤害和收到伤害的数值
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DynamicVar("Floating", 0.5m),
        new DynamicVar("VulnerablePower",1m)
    ];
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png"
    );
    //收到的伤害减半ModifyDamageMultiplicative
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack())
        {
            return 1m;
        }
        FlyingPower Flying = dealer.GetPower<FlyingPower>();
        //如果玩家身上有飞行对有飞行的敌人造成原本伤害
        if (Flying!=default)
        {
            if (Flying.Amount!=0 && target == base.Owner)
            {
                return 1m;
            }
        }
        if (dealer == base.Owner)
        {
            return base.DynamicVars["Floating"].BaseValue;
        }
        if (target == base.Owner)
        {
            return base.DynamicVars["Floating"].BaseValue;
        }
        return 1m;
    }
    //回合开始时
    public override async Task AfterSideTurnStart(CombatSide combatSide, IReadOnlyList<Creature> readOnlyList, ICombatState combatState)
    {
        //如果是玩家的回合开始时降低一层飞行
        if (combatSide == CombatSide.Player)
        {
            // 先把上一轮留下的易伤清掉，再减少一层浮空（新获得的易伤会保留到下一轮）。
            VulnerablePower? oldVulnerable = base.Owner.GetPower<VulnerablePower>();
            if (oldVulnerable != null)
            {
                await PowerCmd.Remove(oldVulnerable);
            }

            await PowerCmd.TickDownDuration(this);
        }
    }

    // 受到的失衡增加 50%（向上取整）。
    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver, decimal amount,
        Creature? target, CardModel? cardSource)
    {
        if (power is AntigravityPower && target == base.Owner && amount > 0m)
        {
            return Math.Ceiling(amount * 0.5m);
        }

        return 0m;
    }

    //作为飞行消失时生效的效果 
    //每失去 1 层浮空，就给予等量的易伤。
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,PowerModel power,Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this || amount >= 0m)
        {
            return;
        }

        int lost = (int)(-amount);
        if (lost > 0)
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, base.Owner, lost, applier, cardSource);
        }
    }

    // 易伤在玩家回合开始时清除（见 AfterSideTurnStart）。
}
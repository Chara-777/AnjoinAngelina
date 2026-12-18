using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
//AntigravityPower为失衡法术的核心powers
[RegisterPower]
//失衡如果超过了 {MAX:diff()} 敌人获得浮空,在玩家回合结束阶段造成超过{MAX:diff()}失衡层数的伤害
//失衡大于{MAX:diff()}*3 会受到超过失衡上线的伤害并失去浮空将其击晕
//每次触发击晕后失衡触发时增加[gold]{MAXADD:diff()}[/gold]
public class AntigravityPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;
    //本回合是否结算过MaxGravity
    private bool Onceperturn = true;
    // 结算过程中 ModifyAmount 会再次触发 AfterPowerAmountChanged，用它避免递归结算。
    private bool _settling;
    // 第一次施加失衡时可能在回调里补重量；补重量期间不要让失衡用 0 重量提前结算。
    private bool _initializingWeight;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png"
    );
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("AntigravityMAX", 0),
        new EnergyVar("AntigravityMAXX", 0)
    ];
    
    /// <summary>确保目标身上有重量；失衡的上限依赖它，遗物不再统一施加。</summary>
    private async Task EnsureWeight(PlayerChoiceContext choiceContext)
    {
        WeightPower? weight = base.Owner.GetPower<WeightPower>();
        if (weight != null && weight.GetWeight() > 0)
        {
            return;
        }

        if (_initializingWeight)
        {
            return;
        }

        _initializingWeight = true;
        try
        {
            if (weight == null)
            {
                weight = await PowerCmd.Apply<WeightPower>(choiceContext, base.Owner, 1m, null, null);
            }

            if (weight != null)
            {
                // 等待重量完全算完；算重量时触发的 Power 变化回调会被上面的标记挡住，
                // 避免失衡拿 WeightPower 初始的 0 重量提前计算上限和触发浮空/击晕。
                await weight.StaticWeight();
            }
        }
        finally
        {
            _initializingWeight = false;
        }
    }

    private int CurrentWeight()
    {
        int weight = base.Owner.GetPower<WeightPower>()?.GetWeight() ?? 1;
        // 防御：重量在初始化前不允许按 0 参与失衡上限计算。
        return weight > 0 ? weight : 1;
    }

    public override async Task AfterSideTurnStart(CombatSide combatSide, IReadOnlyList<Creature> readOnlyList,
        ICombatState combatState)
    {
        await EnsureWeight(new ThrowingPlayerChoiceContext());

        // 每次回合开始都按当前生命重算重量：
        // 退出重进后 DynamicVars 可能被重置成 0，重算能保证和「刚进战斗」时一致，也保证多人两端相同。
        WeightPower? weight = base.Owner.GetPower<WeightPower>();
        if (weight != null)
        {
            await weight.StaticWeight();
        }

        base.DynamicVars["AntigravityMAX"].BaseValue = CurrentWeight() * 10;
        base.DynamicVars["AntigravityMAXX"].BaseValue = base.DynamicVars["AntigravityMAX"].BaseValue*2;
    }

    // 玩家回合结束时结算失衡（原来在敌人回合开始，敌人能先行动一轮）。
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !base.Owner.IsAlive)
        {
            return;
        }

        if (base.Amount < base.DynamicVars["AntigravityMAX"].BaseValue)
        {
            return;
        }

        Onceperturn = true;
        await GravityMax(choiceContext);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        // 正在补重量时，WeightPower 的施加/改层数会回调到这里；此时重量变量还没初始化完成，
        // 先跳过，等 EnsureWeight 结束拿到真实重量后再计算失衡。
        if (_initializingWeight)
        {
            return;
        }

        // 记录本回合谁施加了失衡（供「对称重力」结算用）。
        if (power == this && amount > 0m && applier?.Player is Player appliedBy)
        {
            ImbalanceTracker.Add(appliedBy);
        }

        await EnsureWeight(choiceContext);
        base.DynamicVars["AntigravityMAX"].BaseValue = CurrentWeight() * 10;
        base.DynamicVars["AntigravityMAXX"].BaseValue = base.DynamicVars["AntigravityMAX"].BaseValue*2;
        if (!_settling && base.Amount > 0)
        {
            //每回合第一次到达上线时触发飞行
            if (Onceperturn && base.Amount >= base.DynamicVars["AntigravityMAX"].BaseValue)
            {
                //给予飞行
                Onceperturn = false;
                await PowerCmd.Apply<FloatingPower>(choiceContext, base.Owner, 1m, null, null);
            }

            //到达上线失衡值2倍以上时立刻结算 并击晕对方
            if (base.Amount >= base.DynamicVars["AntigravityMAXX"].BaseValue)
            {
                FloatingPower floatingPower = base.Owner.GetPower<FloatingPower>();
                if (floatingPower != null)
                {
                    if (floatingPower.Amount != 0)
                    {
                        //结束飞行buff
                        await PowerCmd.ModifyAmount(choiceContext, floatingPower, -floatingPower.Amount, base.Owner,
                            null);
                    }
                }

                await GravityMax(choiceContext);

                // 玩家不能被击晕：StunInternal 会抛 "Can't stun a player." 并卡住卡牌结算。
                // 玩家改为施加昏眩（RingingPower），只有敌方怪物保留正常击晕。
                if (base.Owner.IsAlive)
                {
                    if (base.Owner.Player != null)
                    {
                        await PowerCmd.Apply<RingingPower>(choiceContext, base.Owner, 1m, null, null);
                    }
                    else if (base.Owner.Monster != null)
                    {
                        await CreatureCmd.Stun(base.Owner, null);
                    }
                }
            }
        }
    }

    /// <summary>是否有玩家拥有「占位符」（失衡失去时只失去一半）。</summary>
    private bool KeepHalfOnSettle()
    {
        ICombatState? combatState = base.Owner.CombatState;
        if (combatState == null)
        {
            return false;
        }

        foreach (Player player in combatState.Players)
        {
            if (player.Creature.IsAlive && player.Creature.GetPower<GravityRetentionPower>() != null)
            {
                return true;
            }
        }

        return false;
    }

    public async Task GravityMax(PlayerChoiceContext choiceContext)
    {
        if (_settling)
        {
            return;
        }

        _settling = true;

        try
        {
            int total = base.Amount;
            if (total > 0)
            {
                // 结算全部失衡层数的伤害（原来只结算溢出上限的部分）。
                await CreatureCmd.Damage(choiceContext, base.Owner, total, ValueProp.Unpowered, null, null);
            }

            // 默认结算后失去所有失衡；若场上有玩家拥有「占位符」，则只失去一半（保留向上取整）。
            int keep = KeepHalfOnSettle() ? (total + 1) / 2 : 0;
            int reduce = total - keep;
            if (reduce > 0)
            {
                await PowerCmd.ModifyAmount(choiceContext, this, -reduce, base.Owner, null);
            }

            if (base.Amount <= 0)
            {
                await PowerCmd.Remove(this);
            }
        }
        finally
        {
            _settling = false;
        }
    }
}
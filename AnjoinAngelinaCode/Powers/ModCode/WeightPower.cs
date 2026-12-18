using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

[RegisterPower]
public class WeightPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.None;
    // 用 Counter 堆叠类型，这样 UI 会显示层数（层数 = 重量）。
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>显示的数字就是重量。</summary>
    public override int DisplayAmount => GetWeight();

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png"
    );
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("weight", 0)
    ];
    
    // 把多人模式下被放大的敌人最大生命还原成「单人基准」。
    // 原版：敌人 MaxHp = 基础HP × 玩家数 × 幕缩放（Creature.ScaleHpForMultiplayer）。
    private static decimal GetMultiplayerHpScale(ICombatState combatState)
    {
        int players = combatState.Players.Count;
        if (players <= 1)
        {
            return 1m;
        }

        int actIndex = combatState.RunState.CurrentActIndex;
        // 原版只对 0~2 幕有定义，超出的（act 4 类 mod）退回 1.2 避免抛异常。
        decimal actScale = actIndex is >= 0 and <= 2
            ? MultiplayerScalingModel.GetMultiplayerScaling(combatState.Encounter, actIndex)
            : 1.2m;

        return players * actScale;
    }

    public async Task StaticWeight()
    {
        int hp = base.Owner.MaxHp;

        // 只对敌人做还原：玩家与召唤物的最大生命在多人里不会被放大。
        ICombatState? combatState = base.Owner.CombatState;
        if (combatState != null && base.Owner.Side == CombatSide.Enemy)
        {
            decimal scale = GetMultiplayerHpScale(combatState);
            if (scale > 1m)
            {
                hp = (int)(hp / scale);
            }
        }

        int weight = hp / 20;
        if (weight > 10)
        {
            weight = 10;
        }
        else if (weight < 1)
        {
            weight = 1;
        }

        // 失重：按层数降低重量（最低 1 级）。
        int less = base.Owner.GetPower<WeightlessnessPower>()?.Amount ?? 0;
        weight -= less;
        if (weight < 1)
        {
            weight = 1;
        }

        base.DynamicVars["weight"].BaseValue = weight;
        InvokeDisplayAmountChanged();

        // 让描述里的 {Amount} 也能显示当前重量。
        decimal delta = weight - base.Amount;
        if (delta != 0m)
        {
            await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, delta, null, null);
        }
    }
    
    public async Task SetWeight(int WeightInt)
    {
        base.DynamicVars["weight"].BaseValue += WeightInt;
        InvokeDisplayAmountChanged();
    }
    
    public int GetWeight()
    {
        return (int)base.DynamicVars["weight"].BaseValue;
    }
}
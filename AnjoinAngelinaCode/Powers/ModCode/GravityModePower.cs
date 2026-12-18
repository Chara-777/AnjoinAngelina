using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 速充模式：本次战斗中，每当你造成伤害，就对目标施加等量失衡。
/// </summary>
[RegisterPower]
public sealed class GravityModePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<AntigravityPower>("AntigravityPower", 1m),
    ];

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != base.Owner || target == null || !target.IsAlive)
        {
            return;
        }

        if (target.Side == base.Owner.Side || result.UnblockedDamage <= 0m)
        {
            return;
        }

        // 每多一层，额外再施加一次等量失衡（两层 = 2 倍）。
        decimal amount = result.UnblockedDamage * base.Amount * base.DynamicVars["AntigravityPower"].BaseValue;
        await PowerCmd.Apply<AntigravityPower>(
            choiceContext, target, amount, base.Owner, cardSource);
    }
}

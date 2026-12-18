using AnjoinAngelina.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>术士训练：使施加的失衡提高（层数为百分比）。</summary>
[RegisterPower]
public sealed class WarlockTrainingPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    public override decimal ModifyPowerAmountGivenMultiplicative(
        PowerModel power, Creature giver, decimal amount, Creature? target, CardModel? cardSource)
    {
        // 这个钩子返回倍率，默认 1。
        if (giver != base.Owner || power is not AntigravityPower || amount <= 0m)
        {
            return 1m;
        }

        return 1m + base.Amount / 100m;
    }
}

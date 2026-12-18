using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

[RegisterPower]
public class WeightlessnessPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DynamicVar("weight", 0m)
    ];
    /// <summary>临时失重：由本回合结束时要移除的卡设置（例如「特种欢迎的前三名」）。</summary>
    public bool ExpiresThisTurn { get; set; }

    public async Task SetWeight(int WeightInt)
    {
        base.DynamicVars["weight"].BaseValue += WeightInt;
    }
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,PowerModel power,Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this)
        {
            return;
        }

        // 失重层数变化后重算重量（降低量 = 层数）。
        WeightPower? weight = base.Owner.GetPower<WeightPower>();
        if (weight != null)
        {
            await weight.StaticWeight();
        }
    }

    // 临时失重：玩家回合结束时移除自己（移除会触发上面的重量重算）。
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!ExpiresThisTurn || side != CombatSide.Player)
        {
            return;
        }

        await PowerCmd.Remove(this);
    }
}
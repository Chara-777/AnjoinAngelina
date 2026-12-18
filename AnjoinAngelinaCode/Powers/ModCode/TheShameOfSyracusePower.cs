using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

[RegisterPower]
public class TheShameOfSyracusePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png"
    );
    
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != base.Owner && !base.Owner.Pets.Contains<Creature>(dealer))
        {
            return 1m;
        }
        if (!props.IsPoweredAttack())
        {
            return 1m;
        }
        if (cardSource == null)
        {
            return 1m;
        }
        return 2m;
    }
    
    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        // 只在「自己打出攻击牌」时降低层数：敌人打自己、宠物攻击都不算。
        CardPlay? play = command.CardPlay;
        if (play == null)
        {
            return;
        }

        if (play.Card.Owner != base.Owner.Player)
        {
            return;
        }

        if (play.Card.Type != CardType.Attack)
        {
            return;
        }

        await PowerCmd.TickDownDuration(this);
    }
}
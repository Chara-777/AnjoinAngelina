using System.Collections.Generic;
using System.Linq;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>test2：0 费基础技能卡，效果是杀死自己的所有召唤物。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class TestCard2 : ModCardTemplate
{
    private const int BaseEnergyCost = 0;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Basic;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");

    public TestCard2() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        List<Creature> pets = combatState.Allies
            .Where(c => c.PetOwner == base.Owner && c.IsAlive)
            .ToList();

        foreach (Creature pet in pets)
        {
            await CreatureCmd.Kill(pet, this);
        }
    }
}

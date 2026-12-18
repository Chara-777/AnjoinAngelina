using MegaCrit.Sts2.Core.HoverTips;
using AnjoinAngelina.AnjoinAngelinaCode.Send.Replies;
using AnjoinAngelina.AnjoinAngelinaCode.Cards;
using System.Linq;
using AnjoinAngelina.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.AnjoinAngelinaCode.Send;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>天穹间的舞步：拥有飞行时造成的伤害提高 25%(50%)。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class DanceInTheSky : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Power;
    private const CardRarity CardRarityValue = CardRarity.Rare;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardPower.png",
        OverlayScenePath: "");

    public DanceInTheSky() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<FlyingPower>(),
        HoverTipFactory.FromPower<WeightlessnessPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<DanceInTheSkyPower>("DanceInTheSkyPower", 25m),
        new PowerVar<WeightlessnessPower>("WeightlessnessPower", 1m),
        new PowerVar<FlyingPower>("Flying", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 给予所有敌人一层失重。
        if (base.CombatState != null)
        {
            foreach (Creature enemy in base.CombatState.HittableEnemies.ToList())
            {
                WeightlessnessPower? weightlessness = await PowerCmd.Apply<WeightlessnessPower>(
                    choiceContext, enemy, base.DynamicVars["WeightlessnessPower"].BaseValue, base.Owner.Creature, this);
                if (weightlessness != null)
                {
                    // 失重只持续到本回合结束。
                    weightlessness.ExpiresThisTurn = true;
                }
            }
        }

        // 获得 1 层飞行。
        await PowerCmd.Apply<FlyingPower>(choiceContext, base.Owner.Creature,
            base.DynamicVars["Flying"].BaseValue, base.Owner.Creature, this);

        await PowerCmd.Apply<DanceInTheSkyPower>(
            choiceContext, base.Owner.Creature, base.DynamicVars["DanceInTheSkyPower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["DanceInTheSkyPower"].UpgradeValueBy(25m);
    }
}

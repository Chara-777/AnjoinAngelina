using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Combat;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 反重力模式：对所有敌人施加 1 层失重与 30(45) 点失衡。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class Antigravity : ModCardTemplate
{
    private const int BaseEnergyCost = 0;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.AllEnemies;

    private const bool ShowInCardLibrary = true;

    // 额外资源消耗（技力），按 xlsx 设计表。
    private const int LimeCost = 9;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    public Antigravity() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
        this.SecondaryCosts().Set(Lime.LimeId, LimeCost);
    }

    protected override HashSet<CardTag> CanonicalTags => [
        MyTags.Antigravity,
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AntigravityPower>(),
        HoverTipFactory.FromPower<WeightlessnessPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(0m, ValueProp.Move),
        new PowerVar<AntigravityPower>("AntigravityPower", 30m),
        new PowerVar<WeightlessnessPower>("WeightlessnessPower", 1m),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先施加一层临时失重，再施加失衡。
        if (base.CombatState != null)
        {
            foreach (Creature enemy in base.CombatState.HittableEnemies.ToList())
            {
                WeightlessnessPower? weightlessness = await PowerCmd.Apply<WeightlessnessPower>(
                    choiceContext, enemy, base.DynamicVars["WeightlessnessPower"].BaseValue, base.Owner.Creature, this);
                if (weightlessness != null)
                {
                    weightlessness.ExpiresThisTurn = true;
                }
            }
        }
        await PowerCmd.Apply<AntigravityPower>(choiceContext, base.CombatState?.HittableEnemies,
            base.DynamicVars["AntigravityPower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["AntigravityPower"].UpgradeValueBy(15m);
    }
}

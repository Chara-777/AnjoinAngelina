using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 家！我回来了！：清除场上所有「失衡」，
/// 每清除 1 点对全体敌人造成 1 点伤害，每清除 20 点回 1 点能量。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class HomeImBack : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 0;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Token;
    // 目标类型。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = false;


    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public HomeImBack() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust,
        CardKeyword.Retain,
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AntigravityPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 1),
        new DynamicVar("DamageStep", 1m),
        new DynamicVar("DamagePerStep", 1m),
        new DynamicVar("EnergyStep", 20m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        List<Creature> enemies = combatState.HittableEnemies.ToList();
        List<Creature> allCreatures = combatState.Creatures.Where(c => c.IsAlive).ToList();
        decimal cleared = 0m;

        // 清除场上所有失衡（包括友方生物），累计清掉的层数。
        foreach (Creature creature in allCreatures)
        {
            AntigravityPower? imbalance = creature.GetPower<AntigravityPower>();
            if (imbalance == null || imbalance.Amount <= 0)
            {
                continue;
            }

            cleared += imbalance.Amount;
            // 清算后直接移除失衡 Power
            await PowerCmd.Remove(imbalance);
        }

        if (cleared <= 0m)
        {
            return;
        }

        // 每清除 DamageStep 点失衡，对全体敌人各造成 DamagePerStep 点伤害。
        decimal damageStep = base.DynamicVars["DamageStep"].BaseValue;
        decimal damage = Math.Floor(cleared / damageStep) * base.DynamicVars["DamagePerStep"].BaseValue;
        if (damage > 0m)
        {
            foreach (Creature enemy in enemies)
            {
                await CreatureCmd.Damage(choiceContext, enemy, damage, ValueProp.Unpowered, this, null);
            }
        }

        // 每清除 EnergyStep 点失衡，获得 Energy 点能量。
        decimal energyStep = base.DynamicVars["EnergyStep"].BaseValue;
        int energy = (int)(Math.Floor(cleared / energyStep) * base.DynamicVars.Energy.IntValue);
        if (energy > 0)
        {
            await PlayerCmd.GainEnergy(energy, base.Owner);
        }
    }
}

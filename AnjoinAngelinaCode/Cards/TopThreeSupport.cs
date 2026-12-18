using AnjoinAngelina.AnjoinAngelinaCode.Cards;
using AnjoinAngelina.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Send;
using AnjoinAngelina.AnjoinAngelinaCode.Send.Replies;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>最受特种干员欢迎的辅助前三名：0 费 3 秋绪，给予全体敌人失重。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class TopThreeSupport : ModCardTemplate
{
    // 额外资源消耗（技力），按 xlsx 设计表。
    private const int LimeCost = 3;

    private const int BaseEnergyCost = 0;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public TopThreeSupport() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {        this.SecondaryCosts().Set(Lime.LimeId, LimeCost);
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust,
    ];


    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<WeightlessnessPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<WeightlessnessPower>("WeightlessnessPower", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }
        foreach (Creature enemy in combatState.HittableEnemies)
        {
            WeightlessnessPower? weightlessness = await PowerCmd.Apply<WeightlessnessPower>(choiceContext, enemy, base.DynamicVars["WeightlessnessPower"].BaseValue, base.Owner.Creature, this);
        if (weightlessness != null)
        {
            // 本卡的失重只持续到本回合结束（永久失重仍由其它卡提供）。
            weightlessness.ExpiresThisTurn = true;
        }
        }
    }

    protected override void OnUpgrade()
    {
        // 升级不再移除消耗，而是让本回合的失重变成 2 点（重量额外多降 1）。
        base.DynamicVars["WeightlessnessPower"].UpgradeValueBy(1m);
    }
}

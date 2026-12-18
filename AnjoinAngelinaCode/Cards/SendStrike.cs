using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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

/// <summary>寄件打击：造成 7(10) 伤害；寄送 1 张手牌；若寄出的是攻击牌，造成 6(9) 点失衡并回复 2 点技力。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class SendStrike : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.AnyEnemy;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardAttack.png");

    public SendStrike() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7m, ValueProp.Move),
        new PowerVar<AntigravityPower>("AntigravityPower", 6m),
        SecondaryResourceVars.For("Lime", Lime.LimeId, 2),
        new CardsVar("SendCount", 1),
    ];

    protected override HashSet<CardTag> CanonicalTags => [MyTags.Send, MyTags.Antigravity];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<SendPower>(),
        HoverTipFactory.FromPower<AntigravityPower>(),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);

        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
        if (send == null || !send.HasSendSpace)
        {
            return;
        }

        int want = base.DynamicVars["SendCount"].IntValue;
        int max = Math.Min(want, send.RemainingCapacity);
        if (max <= 0)
        {
            return;
        }

        List<CardModel> chosen = (await CardSelectCmd.FromHand(
            choiceContext, base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1, max), null, this)).ToList();
        if (chosen.Count == 0)
        {
            return;
        }

        bool isAttack = chosen.Any(c => c.Type == CardType.Attack);

        foreach (CardModel card in chosen)
        {
            await send.SetSelectedCard(choiceContext, card);
        }

        if (isAttack)
        {
            Creature? imbalanceTarget = GetImbalanceTarget(cardPlay.Target);
            if (imbalanceTarget != null)
            {
                await PowerCmd.Apply<AntigravityPower>(choiceContext, imbalanceTarget,
                    base.DynamicVars["AntigravityPower"].BaseValue, base.Owner.Creature, this);
            }

            await SecondaryResourceCmd.Gain(base.Owner, Lime.LimeId, base.DynamicVars["Lime"].IntValue);
        }
    }

    /// <summary>
    /// 失衡优先给原目标；如果原目标已经在这张牌造成的伤害中死亡，则随机选一个存活的可命中敌人。
    /// </summary>
    private Creature? GetImbalanceTarget(Creature? originalTarget)
    {
        if (originalTarget != null && originalTarget.IsAlive)
        {
            return originalTarget;
        }

        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return null;
        }

        List<Creature> candidates = combatState.HittableEnemies.Where(c => c.IsAlive).ToList();
        if (candidates.Count == 0)
        {
            return null;
        }

        return base.Owner.RunState.Rng.CombatTargets.NextItem(candidates);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m);
        base.DynamicVars["AntigravityPower"].UpgradeValueBy(3m);
    }
}

using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 源石爆发：给予所有生物 12 点失衡；获得 5(7) 点技力；
/// 将手牌中的 1 张实验性源石转变为失控的源石。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class OriginiumBurst : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Attack;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardAttack.png");

    public OriginiumBurst() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [MyTags.Antigravity];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AntigravityPower>(),
        HoverTipFactory.FromCard<ExperimentalOriginium>(),
        HoverTipFactory.FromCard<RunawayOriginium>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<AntigravityPower>("Burst", 12m),
        SecondaryResourceVars.For("Lime", Lime.LimeId, 5),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ICombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        foreach (Creature creature in combatState.Creatures.Where(c => c.IsAlive).ToList())
        {
            await PowerCmd.Apply<AntigravityPower>(choiceContext, creature,
                base.DynamicVars["Burst"].BaseValue, base.Owner.Creature, this);
        }

        await SecondaryResourceCmd.Gain(base.Owner, Lime.LimeId, base.DynamicVars["Lime"].IntValue);

        // 添加一张失控的源石到手牌。
        CardModel runaway = combatState.CreateCard<RunawayOriginium>(base.Owner);
        await CardPileCmd.AddGeneratedCardToCombat(runaway, PileType.Hand, base.Owner);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Lime"].UpgradeValueBy(2m);
    }
}

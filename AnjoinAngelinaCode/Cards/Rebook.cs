using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>改签：将寄送队列中的所有牌变化为随机牌（所有职业的卡池）。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class Rebook : ModCardTemplate
{
    private const int BaseEnergyCost = 2;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Rare;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public Rebook() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        SendPower? send = base.Owner.Creature.GetPower<SendPower>();
        if (send == null)
        {
            return;
        }

        List<CardModel> queued = send.GetSelectedCard().ToList();
        if (queued.Count == 0)
        {
            return;
        }

        // 随机池：所有职业的卡池（含本角色）。
        List<CardModel> pool = ModelDb.AllCharacterCardPools
            .SelectMany(p => p.GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint))
            .Distinct()
            .ToList();

        if (pool.Count == 0)
        {
            return;
        }

        foreach (CardModel oldCard in queued)
        {
            CardModel replacement = CardFactory.GetDistinctForCombat(base.Owner, pool, 1,
                base.Owner.RunState.Rng.CombatCardGeneration).First();

            if (base.IsUpgraded)
            {
                CardCmd.Upgrade(replacement, CardPreviewStyle.None);
            }

            // 必须走 AddGeneratedCardToCombat 登记进 CombatState，否则之后打出会崩。
            await CardPileCmd.AddGeneratedCardToCombat(replacement, PileType.Exhaust, base.Owner);
            send.ReplaceInQueue(oldCard, replacement);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

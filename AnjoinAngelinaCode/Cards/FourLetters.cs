using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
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
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>四封信件：从抽牌堆、消耗堆、弃牌堆、手牌中各选择一张牌寄送出去。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class FourLetters : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Rare;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public FourLetters() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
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

        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);

        if (send == null)
        {
            return;
        }

        PlayerCombatState piles = base.Owner.PlayerCombatState;
        CardSelectorPrefs prefs = new(CardSelectorPrefs.ExhaustSelectionPrompt, 1);

        foreach (CardPile pile in new[] { piles.DrawPile, piles.DiscardPile })
        {
            if (!send.HasSendSpace || pile.Cards.Count == 0)
            {
                continue;
            }

            CardModel? picked = (await CardSelectCmd.FromCombatPile(
                choiceContext, pile, base.Owner, prefs)).FirstOrDefault();

            if (picked != null)
            {
                await send.SetSelectedCard(choiceContext, picked);
            }
        }

        if (send.HasSendSpace && piles.Hand.Cards.Count > 0)
        {
            CardModel? fromHand = (await CardSelectCmd.FromHand(
                choiceContext, base.Owner, prefs, null, this)).FirstOrDefault();

            if (fromHand != null)
            {
                await send.SetSelectedCard(choiceContext, fromHand);
            }
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

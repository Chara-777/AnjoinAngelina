using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>丢失的包裹：从寄送队列中选择一张牌，将其移出队列，不再送达。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class LostParcel : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public LostParcel() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
    ];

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

        // 从寄送队列中任意选择任意数量的牌（0 ~ 当前队列数）。
        CardSelectorPrefs prefs = new(CardSelectorPrefs.RemoveSelectionPrompt, 0, queued.Count);

        IEnumerable<CardModel> chosen = await CardSelectCmd.FromSimpleGrid(
            choiceContext, queued, base.Owner, prefs);

        foreach (CardModel card in chosen.ToList())
        {
            send.RemoveFromQueue(card);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}

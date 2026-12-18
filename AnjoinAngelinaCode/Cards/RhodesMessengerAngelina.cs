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

/// <summary>罗德岛的信使安洁莉娜：0 费 3 秋绪，获得格挡并将三张包裹加入手牌。</summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class RhodesMessengerAngelina : ModCardTemplate
{
    private const int BaseEnergyCost = 2;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Common;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png",
        OverlayScenePath: "");

    public RhodesMessengerAngelina() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {        
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("Parcels", 2),
    ];


    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<Parcels>(),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }
        for (int i = 0; i < base.DynamicVars["Parcels"].IntValue; i++)
        {
            CardModel parcel = combatState.CreateCard<Parcels>(base.Owner);
            await CardPileCmd.Add(parcel, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Parcels"].UpgradeValueBy(1m);
    }
}

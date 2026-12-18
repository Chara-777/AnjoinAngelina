using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 空中投递：从手牌中任选最多 3(5) 张牌寄送出去；每寄送 1 张获得 4 点格挡。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class AerialDelivery : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override bool GainsBlock => true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");

    public AerialDelivery() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("MaxSend", 3),
        // 用 BlockVar 而不是普通数值变量，敏捷/脆弱和卡面预览才会作用于格挡。
        new BlockVar(4m, ValueProp.Move),
        new CardsVar("PerUnit", 1),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
        if (send == null)
        {
            return;
        }

        List<CardModel> hand = PileType.Hand.GetPile(base.Owner).Cards.ToList();
        int max = Math.Min(base.DynamicVars["MaxSend"].IntValue, hand.Count);
        max = Math.Min(max, send.RemainingCapacity);
        if (max <= 0)
        {
            return;
        }

        IEnumerable<CardModel> chosen = await CardSelectCmd.FromHand(
            choiceContext, base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, max),
            null, this);

        List<CardModel> cards = chosen.ToList();
        if (cards.Count == 0)
        {
            return;
        }

        foreach (CardModel card in cards)
        {
            await send.SetSelectedCard(choiceContext, card);
        }

        int unit = Math.Max(1, base.DynamicVars["PerUnit"].IntValue);
        int groups = cards.Count / unit;
        for (int i = 0; i < groups; i++)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        // 3 → 4
        base.DynamicVars["MaxSend"].UpgradeValueBy(1);
    }
}

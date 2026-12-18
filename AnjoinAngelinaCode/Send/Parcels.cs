using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Send;

[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class Parcels : deliveredPower
{
    // 基础耗能。
    private const int BaseEnergyCost = 0;

    // 卡牌类型。
    private const CardType CardKind = CardType.Status;

    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Token;

    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.Self;

    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/Parcels.png");

    public Parcels() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(5m, ValueProp.Move),
        new CardsVar("Count", 1),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override async Task OnDelivered(PlayerChoiceContext choiceContext)
    {
        // 随机获取「收到包裹的玩家」的职业卡，而不是拥有者的。
        Player recipient = Recipient ?? base.Owner;
        int count = base.DynamicVars["Count"].IntValue;
        await CardCmd.Exhaust(choiceContext, this);
        for (int i = 0; i < count; i++)
        {
            CardModel canonical = CardFactory.GetForCombat(recipient, recipient.Character.CardPool.
                GetUnlockedCards(recipient.UnlockState, recipient.RunState.CardMultiplayerConstraint), 1, recipient.RunState.Rng.CombatCardGeneration).First();
            // GetForCombat 已经返回登记进当前战斗的卡，不能再 CreateCard。
            CardModel cards = canonical;
            if (base.IsUpgraded)
            {
                CardCmd.Upgrade(cards, CardPreviewStyle.None);
            }
            await CardPileCmd.AddGeneratedCardToCombat(cards, PileType.Hand, recipient);
        }
    }
}
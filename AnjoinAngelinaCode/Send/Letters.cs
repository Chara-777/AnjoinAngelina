using AnjoinAngelina.AnjoinAngelinaCode;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Send;

[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class Letters : deliveredPower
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
        PortraitPath: $"{Entry.ResPath}/images/cards/Letters.png");
    
    public Letters() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable,
        AnjoinAngelina.AnjoinAngelinaCode.Keywords.ModKeywords.Delivered
    ];
    
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
    ];

    /// <summary>被「邮箱」解锁后打出：消耗自己并获得 1 点技力（不触发送达效果、不拿回信）。</summary>
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await SecondaryResourceCmd.Gain(base.Owner, Lime.LimeId, 1);
        await CardCmd.Exhaust(choiceContext, this);
    }

    protected override async Task OnDelivered(PlayerChoiceContext choiceContext)
    {
        //随机获取1个在角色池里的卡片
        CardModel canonical = CardFactory.GetDistinctForCombat(base.Owner,
            ModelDb.CardPool<SendCardPool>().GetUnlockedCards(base.Owner.UnlockState,
                base.Owner.RunState.CardMultiplayerConstraint), 1,
            base.Owner.RunState.Rng.CombatCardGeneration).First();
        // GetDistinctForCombat 已经返回登记进当前战斗的卡，不能再 CreateCard。
        CardModel cards = canonical;
        if (base.IsUpgraded)
        {
            CardCmd.Upgrade(cards, CardPreviewStyle.None);
        }
        await CardCmd.Exhaust(choiceContext, this);
        // 送达给谁就进谁的手牌。
        Player recipient = Recipient ?? base.Owner;
        await CardPileCmd.AddGeneratedCardToCombat(cards, PileType.Hand, recipient);
    }
}
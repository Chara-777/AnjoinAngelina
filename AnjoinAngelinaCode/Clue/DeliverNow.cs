using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 立刻寄送：把当前所有「寄送」中的牌立即送达。
/// 由线索二选择触发，也可以单独打出。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class DeliverNow : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 0;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Token;
    // 目标类型。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = false;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/ClueTwo.png",
        OverlayScenePath: "");

    public DeliverNow() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>

    [


    ];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DeliverAll(choiceContext, base.Owner);
    }

    /// <summary>
    /// 对队伍里每个玩家，把其寄送队列里的牌立即送达。
    /// </summary>
    public static async Task DeliverAll(PlayerChoiceContext choiceContext, Player owner)
    {
        IEnumerable<Creature> teammates = from c in owner.Creature.CombatState.GetTeammatesOf(owner.Creature)
                                          where c != null && c.IsAlive && c.IsPlayer
                                          select c;

        foreach (Creature item in teammates)
        {
            SendPower? send = item.GetPower<SendPower>();
            if (send != null)
            {
                await send.Deliverimmediately(choiceContext, item.Player);
            }
        }
    }
}

using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 信使转交：抽 2(3) 张牌；将手牌中所有无法打出的牌寄送出去；再按本次寄送数量抽牌。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class CourierForward : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");

    public CourierForward() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("Draw", 1),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 把所有无法打出的手牌寄送出去；每寄送一张，就抽 {Draw} 张牌。
        List<CardModel> unplayable = PileType.Hand.GetPile(base.Owner).Cards
            .Where(c => c.Keywords.Contains(CardKeyword.Unplayable))
            .ToList();

        if (unplayable.Count == 0)
        {
            return;
        }

        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
        if (send == null)
        {
            return;
        }

        int take = Math.Min(unplayable.Count, send.RemainingCapacity);
        if (take <= 0)
        {
            return;
        }

        foreach (CardModel card in unplayable.Take(take))
        {
            await send.SetSelectedCard(choiceContext, card);
        }

        // 结算方式：先统计寄送数量，最后一次性抽「每张 Draw 张 × 寄送数」。
        // 卡面文本仍写成「每寄送一张牌就抽 Draw 张」，效果一致但动画只播一次。
        int totalDraw = take * base.DynamicVars["Draw"].IntValue;
        if (totalDraw > 0)
        {
            await CardPileCmd.Draw(choiceContext, totalDraw, base.Owner);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Draw"].UpgradeValueBy(1);
    }
}

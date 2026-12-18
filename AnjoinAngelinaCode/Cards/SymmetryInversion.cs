using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class SymmetryInversion : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 4;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Rare;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");
    
    public SymmetryInversion() : base(BaseEnergyCost, CardKind,CardRarityValue,CardTarget,ShowInCardLibrary)
    {
    }
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> list = PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => typeof(SymmetryInversion).IsInstanceOfType(c) == false && c.EnergyCost.CostsX == false && c.Keywords.Contains(CardKeyword.Unplayable) == false).ToList();
        ICombatState? combatState = base.Owner.Creature.CombatState;

        foreach (CardModel card in list)
        {
            // 必须用 CreateCard 从原型生成：CreateClone 出来的实例不在 CombatState 里，
            // 自动打出后（尤其是能力牌）会在回合结束 FlushPlayerHand 时崩。
            CardModel canonical = card.CanonicalInstance ?? card;
            CardModel cardModel = combatState != null
                ? combatState.CreateCard(canonical, base.Owner)
                : card.CreateClone();

            if (card.IsUpgraded && !cardModel.IsUpgraded)
            {
                CardCmd.Upgrade(cardModel, CardPreviewStyle.None);
            }

            if (card.GetKeywordsWithSources(KeywordSources.Local).Contains(CardKeyword.Exhaust) == false)
            {
                cardModel.AddKeyword(CardKeyword.Exhaust);
            }

            if (base.IsUpgraded && !cardModel.IsUpgraded)
            {
                CardCmd.Upgrade(cardModel, CardPreviewStyle.None);
            }

            await CardCmd.AutoPlay(choiceContext, cardModel, null);
        }
    }
}
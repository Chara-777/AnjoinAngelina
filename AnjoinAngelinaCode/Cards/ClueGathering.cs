using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class ClueGathering: ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;

    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;

    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Uncommon;

    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.Self;

    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");

    public ClueGathering() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        //设置反重力的数值
        new DynamicVar("clue", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.DynamicVars["clue"].BaseValue >= 1)
        {
            base.DynamicVars["clue"].BaseValue -= 1;
        }

        if (base.DynamicVars["clue"].BaseValue < 1)
        {
            CardModel? cards = ClueRandom.Create(base.Owner);
            if (cards != null)
            {
                await Powers.Clue.TryAddCard(base.Owner, cards, choiceContext);
            }
            await CardCmd.Exhaust(choiceContext, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["clue"].BaseValue = 1m;
    }
}
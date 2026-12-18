using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 稀有技能：费用 1、2 技力，抽 5(7) 张牌，然后丢弃手牌中所有无法打出的牌。
/// （被「邮箱」解锁的信件不再带有「无法打出」，因此会被保留。）
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class LetterSieve : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    private const int LimeCost = 3;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");

    public LetterSieve() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
        this.SecondaryCosts().Set(Lime.LimeId, LimeCost);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("Draw", 5),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draw"].BaseValue, base.Owner);

        List<CardModel> unplayable = PileType.Hand.GetPile(base.Owner).Cards
            .Where(c => c.Keywords.Contains(CardKeyword.Unplayable))
            .ToList();

        if (unplayable.Count > 0)
        {
            await CardCmd.Discard(choiceContext, unplayable);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Draw"].UpgradeValueBy(2m);
    }
}

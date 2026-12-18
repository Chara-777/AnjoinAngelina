using AnjoinAngelina.AnjoinAngelinaCode.Send;
using AnjoinAngelina.AnjoinAngelinaCode.Send.Replies;
using AnjoinAngelina.AnjoinAngelinaCode.Cards;
using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class HomeFirstAid : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 2;
    // 卡牌类型。
    private const CardType CardKind = CardType.Attack;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Rare;
    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.RandomEnemy;

    private const bool ShowInCardLibrary = true;
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardAttack.png");
    
    public HomeFirstAid() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => 
    [
        HoverTipFactory.FromPower<AntigravityPower>(),

        HoverTipFactory.FromCard<ExperimentalOriginium>()
    ];
    protected override HashSet<CardTag> CanonicalTags => [
        MyTags.Antigravity, // 添加自定义tag
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        // 攻击类卡牌但本身不造成伤害：补 0 值 DamageVar，避免随机数预测类 mod 模拟攻击时取不到伤害。
        new DamageVar(0m, ValueProp.Move),

        //设置反重力的数值
        new PowerVar<AntigravityPower>("AntigravityPower",10m),
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> list = GetExperimentalOriginium(base.Owner).ToList();
        foreach (CardModel item in list)
        {
            await CardCmd.Exhaust(choiceContext, item);
        }
        for (var i = 0; i < list.Count; i++)
        {
            await PowerCmd.Apply<AntigravityPower>(choiceContext,cardPlay.Target, 
                base.DynamicVars["AntigravityPower"].BaseValue, base.Owner.Creature, this);
        }
        list.Clear();
    }
    private static IEnumerable<CardModel> GetExperimentalOriginium(Player owner)
    {
        return (owner.PlayerCombatState.AllCards.Where((CardModel c) => c.Type == CardType.Status && c.Pile.Type != PileType.Exhaust && c.Title == new ExperimentalOriginium().Title));
    }

    protected override void OnUpgrade()
    {
        DynamicVars["AntigravityPower"].UpgradeValueBy(2m);
    }
}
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

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class EmergencyTransport : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Rare;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    
    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 AnjoinAngelina/images/cards/AnjoinAngelinaDefend.png。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");
    
    public EmergencyTransport() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<SendPower>(1m)
    ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => 
    [
        HoverTipFactory.FromPower<SendPower>()
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];
    
    protected override HashSet<CardTag> CanonicalTags =>
    [
        MyTags.Send,
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> list = PileType.Hand.GetPile(base.Owner).Cards.ToList();
        SendPower sendPowers = await PowerCmd.Apply<SendPower>(choiceContext,base.Owner.Creature, base.DynamicVars["SendPower"].BaseValue, base.Owner.Creature, this);
        int take = Math.Min(list.Count, sendPowers.RemainingCapacity);
        if (take <= 0)
        {
            return;
        }

        for (int i = 0; i < take; i++)
        {
            await sendPowers.SetSelectedCard(choiceContext, list[i]);
        }
        await CardPileCmd.Draw(choiceContext, take, base.Owner);
    }
    
    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
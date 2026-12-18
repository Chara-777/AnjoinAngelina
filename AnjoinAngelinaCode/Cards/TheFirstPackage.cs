using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
[RegisterCharacterStarterCard(typeof(AnjoinAngelinaCharacter))]
public class TheFirstPackage : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Basic;
    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    
    public override CardAssetProfile AssetProfile => new(
        // 图片实际文件名是 Thefirstpackage.png（小写 f/p），不是类名 TheFirstPackage.png。
        PortraitPath: $"{Entry.ResPath}/images/cards/Thefirstpackage.png");
    
    public TheFirstPackage() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    //添加描述
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<SendPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<SendPower>(1m),
    ];

    protected override HashSet<CardTag> CanonicalTags =>
    [
        MyTags.Send,
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        SendPower sendPowers = await PowerCmd.Apply<SendPower>(choiceContext, base.Owner.Creature,
            base.DynamicVars["SendPower"].BaseValue, base.Owner.Creature, this);
        if (sendPowers == null || !sendPowers.HasSendSpace)
        {
            return;
        }

        CardModel cardModel = (await CardSelectCmd.FromHand(choiceContext, base.Owner, new CardSelectorPrefs
            (CardSelectorPrefs.ExhaustSelectionPrompt, 1), null, this)).FirstOrDefault();
        if (cardModel != null)
        {
            await sendPowers.SetSelectedCard(choiceContext, cardModel);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
using MegaCrit.Sts2.Core.CardSelection;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.AnjoinAngelinaCode.Send;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 他人的包裹：获得 6(8) 点格挡；手牌中有「包裹」时额外 +3；并将手牌中 1 张「包裹」寄送出去。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class OthersParcel : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Common;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardSkill.png");

    public OthersParcel() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<Parcels>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(6m, ValueProp.Move),
        new DynamicVar("Bonus", 3m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block.BaseValue, ValueProp.Move, cardPlay);

        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
        if (send == null || !send.HasSendSpace)
        {
            return;
        }

        CardModel? chosen = (await CardSelectCmd.FromHand(
            choiceContext, base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            null, this)).FirstOrDefault();
        if (chosen == null)
        {
            return;
        }

        await send.SetSelectedCard(choiceContext, chosen);

        // 送出的牌是「包裹」时，再获得额外格挡。
        if (chosen is Parcels)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature,
                base.DynamicVars["Bonus"].BaseValue, ValueProp.Move, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(2m);
    }
}

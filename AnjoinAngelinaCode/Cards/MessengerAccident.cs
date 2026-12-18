using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

/// <summary>
/// 信使的意外：这场战斗中每累计寄送 5 张牌，向线索库加入一张随机线索。
/// 升级后改为打出时直接获得一张线索。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class MessengerAccident : ModCardTemplate
{
    private const int BaseEnergyCost = 2;
    private const CardType CardKind = CardType.Power;
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    private const TargetType CardTarget = TargetType.Self;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardPower.png",
        OverlayScenePath: "");

    public MessengerAccident() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<MessengerAccidentPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<MessengerAccidentPower>("MessengerAccidentPower", 2m),
        new CardsVar("Threshold", 3),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 升级后：打出时直接获得一张线索。
        if (base.IsUpgraded)
        {
            CardModel? clue = ClueRandom.Create(base.Owner);
            if (clue != null)
            {
                await AnjoinAngelina.AnjoinAngelinaCode.Powers.Clue.TryAddCard(base.Owner, clue, choiceContext);
            }
        }
        MessengerAccidentPower? power = await PowerCmd.Apply<MessengerAccidentPower>(
            choiceContext, base.Owner.Creature, base.DynamicVars["MessengerAccidentPower"].BaseValue,
            base.Owner.Creature, this);
        if (power != null)
        {
            power.Threshold = base.DynamicVars["Threshold"].IntValue;
        }
    }
}

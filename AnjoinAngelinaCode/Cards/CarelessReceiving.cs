using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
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
/// 粗心的收件：造成 6 点伤害，并将弃牌堆中的 1(2) 张牌寄送出去。不消耗技力。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class CarelessReceiving : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Attack;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型。
    private const TargetType CardTarget = TargetType.AnyEnemy;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardAttack.png");

    public CarelessReceiving() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<SendPower>(),
    ];

    protected override HashSet<CardTag> CanonicalTags =>
    [
        MyTags.Send,
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new PowerVar<SendPower>("SendPower", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        SendPower? send = await PowerCmd.Apply<SendPower>(
            choiceContext, base.Owner.Creature,
            base.DynamicVars["SendPower"].BaseValue, base.Owner.Creature, this);
        if (send == null)
        {
            return;
        }

        int count = base.DynamicVars["SendPower"].IntValue;
        for (int i = 0; i < count; i++)
        {
            if (!send.HasSendSpace)
            {
                break;
            }

            IReadOnlyList<CardModel> discard = PileType.Discard.GetPile(base.Owner).Cards;
            if (discard.Count == 0)
            {
                break;
            }

            CardModel? picked = (await CardSelectCmd.FromSimpleGrid(choiceContext, discard, base.Owner,
                new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1))).FirstOrDefault();
            if (picked == null)
            {
                break;
            }

            await send.SetSelectedCard(choiceContext, picked);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：寄送数 1→2
        base.DynamicVars["SendPower"].UpgradeValueBy(1m);
    }
}

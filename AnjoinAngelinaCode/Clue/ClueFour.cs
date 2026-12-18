using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 乌萨斯学生自治团：选择一名玩家，其获得 2 能量、5 格挡并抽 1 张牌；
/// 然后你抽 2 张牌并获得 1 能量。
/// 没有其他存活玩家时只结算后半段。
/// </summary>
[RegisterCard(typeof(ClueCardPool))]
public class ClueFour : ModCardTemplate
{
    private const int BaseEnergyCost = 1;
    private const CardType CardKind = CardType.Skill;
    private const CardRarity CardRarityValue = CardRarity.Ancient;
    private const TargetType CardTarget = TargetType.AnyPlayer;
    private const bool ShowInCardLibrary = true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png",
        FramePath: $"{Entry.ResPath}/images/cards/Blank.png",
        PortraitBorderPath: $"{Entry.ResPath}/images/cards/Blank.png",
        BannerTexturePath: $"{Entry.ResPath}/images/cards/Blank.png",
        AncientBorderPath: $"{Entry.ResPath}/images/cards/Blank.png",
        AncientTextBgPath: $"{Entry.ResPath}/images/cards/Blank.png",
        AncientBannerPath: $"{Entry.ResPath}/images/cards/Blank.png",
        VisualStyle: CardVisualStyle.Ancient,
        OverlayScenePath: "");

    public ClueFour() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar("Energy", 2),
        new BlockVar(5m, ValueProp.Move),
        new CardsVar("Draw", 1),
        new EnergyVar("Energys", 1),
        new CardsVar("Draws", 2),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? target = cardPlay.Target?.Player;

        bool hasOther = base.CombatState.GetTeammatesOf(base.Owner.Creature)
            .Any(c => c.IsPlayer && c.IsAlive && c != base.Owner.Creature);

        // 前半段：给选中的玩家（没有其他存活玩家时跳过）。
        if (target != null && (target != base.Owner || hasOther))
        {
            await PlayerCmd.GainEnergy(base.DynamicVars["Energy"].BaseValue, target);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draw"].BaseValue, target);
            await CreatureCmd.GainBlock(target.Creature, DynamicVars.Block, null);
        }

        // 后半段：使用者抽 2 张牌并获得 1 能量。
        await PlayerCmd.GainEnergy(base.DynamicVars["Energys"].BaseValue, base.Owner);
        await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draws"].BaseValue, base.Owner);
    }
}

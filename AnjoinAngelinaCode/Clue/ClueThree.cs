using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 黑钢：消耗 10 金币，召唤一名 50 点生命的黑钢盟友。
/// 盟友会替你承受未被阻挡的攻击伤害，并对伤害来源造成 6 点伤害。
/// 已有存活的盟友时，改为把它回满血。
/// </summary>
[RegisterCard(typeof(ClueCardPool))]
public class ClueThree : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 0;

    // 卡牌类型。
    private const CardType CardKind = CardType.Power;

    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Ancient;

    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;

    // 是否在卡牌图鉴中显示。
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

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<BlackSteelAllyPower>(),
    ];

    public ClueThree() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GoldVar("GoldCost", 10),
        new DynamicVar("AllyHp", 50m),
        new DynamicVar("Thorns", 6m),
        new CardsVar("LimePerHit", 1),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal cost = base.DynamicVars["GoldCost"].BaseValue;
        decimal pay = Math.Min(base.Owner.Gold, cost);
        if (pay > 0m)
        {
            await PlayerCmd.LoseGold(pay, base.Owner);
        }

        ICombatState combatState = base.Owner.Creature.CombatState;
        decimal hp = base.DynamicVars["AllyHp"].BaseValue;
        decimal thorns = base.DynamicVars["Thorns"].BaseValue;

        // 已有存活的黑钢盟友 -> 回满血，不重复召唤。
        // 黑钢盟友同样只能有一只：已有存活 -> 只回满血。
        Creature? existing = combatState.Allies.FirstOrDefault(
            c => c.PetOwner == base.Owner
                 && c.IsAlive
                 && c.Monster.GetType() == typeof(Monsters.BlackSteelAllyMonster));

        if (existing != null && existing.IsAlive)
        {
            await CreatureCmd.SetMaxHp(existing, hp);
            await CreatureCmd.SetCurrentHp(existing, hp);
            return;
        }

        // 召唤新的黑钢盟友（雷蛇 PNG 模型）。
        MonsterModel monster = ModelDb.Monster<Monsters.BlackSteelAllyMonster>().ToMutable();
        Creature pet = combatState.CreateCreature(monster, base.Owner.Creature.Side, null);

        await CreatureCmd.SetMaxHp(pet, hp);
        await CreatureCmd.SetCurrentHp(pet, hp);
        await PlayerCmd.AddPet(pet, base.Owner);

        BlackSteelAllyPower? allyPower = await PowerCmd.Apply<BlackSteelAllyPower>(
            choiceContext, pet, thorns, base.Owner.Creature, this);
        if (allyPower != null)
        {
            allyPower.LimeGain = base.DynamicVars["LimePerHit"].IntValue;
        }

        // 等原版布局完成后再摆位，避免所有召唤物一起跳动。
        await Cmd.Wait(0.1f);
        Monsters.SummonPositioning.Apply(base.Owner);
    }
}

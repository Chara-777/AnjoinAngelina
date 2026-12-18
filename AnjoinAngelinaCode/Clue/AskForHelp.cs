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
/// 请人帮忙：消耗金币，从两名企鹅物流员工中随机召唤一名。
/// 如果上一名员工还活着，则改为把它回满血（不重复召唤）。
/// </summary>
[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class AskForHelp : ModCardTemplate
{
	// 1 号员工生命值。
	private const int FirstEmployeeHp = 30;
	// 2 号员工生命值。
	private const int SecondEmployeeHp = 40;
	// 雇佣费用。
	private const decimal HireCost = 10m;
	// 1 号员工（0）/ 2 号员工（1）。
	private const int FirstEmployee = 0;
	private const int SecondEmployee = 1;

	// 基础耗能。
	private const int BaseEnergyCost = 0;
	// 卡牌类型。
	private const CardType CardKind = CardType.Skill;
	// 卡牌稀有度。
	private const CardRarity CardRarityValue = CardRarity.Token;
	// 目标类型。
	private const TargetType CardTarget = TargetType.Self;
	// 是否在卡牌图鉴中显示。
	private const bool ShowInCardLibrary = false;

	public override CardAssetProfile AssetProfile => new(
		PortraitPath: $"{Entry.ResPath}/images/cards/ClueTwo.png",
		OverlayScenePath: "");

	public AskForHelp() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
	{
	}

	public override IEnumerable<CardKeyword> CanonicalKeywords =>
	[
		CardKeyword.Exhaust
	];

	protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
	[
		HoverTipFactory.FromPower<PenguinEmployeePower>(),
	];

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new GoldVar(10),
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CallForHelp(choiceContext, base.Owner, base.DynamicVars.Gold.BaseValue);
	}

	/// <summary>
	/// 扣钱并随机召唤一名员工。
	/// </summary>
	public static async Task CallForHelp(PlayerChoiceContext choiceContext, Player owner, decimal cost)
	{
		// 扣钱：钱不够就扣光（与线索三的写法一致）。
		decimal pay = Math.Min(owner.Gold, cost);
		if (pay > 0m)
		{
			await PlayerCmd.LoseGold(pay, owner);
		}

		// 优先召唤场上没有的员工；两只都在则随机（只回满血）。
		ICombatState state = owner.Creature.CombatState;
		bool hasFirst = state.Allies.Any(c => c.IsAlive && c.Monster is Monsters.PenguinEmployee1);
		bool hasSecond = state.Allies.Any(c => c.IsAlive && c.Monster is Monsters.PenguinEmployee2);

		bool second;
		if (hasFirst && !hasSecond)
		{
			second = true;
		}
		else if (hasSecond && !hasFirst)
		{
			second = false;
		}
		else if (hasFirst && hasSecond)
		{
			// 两只都在：优先补给生命值更低的那一只。
			Creature firstPet = state.Allies.First(
				c => c.IsAlive && c.Monster is Monsters.PenguinEmployee1);
			Creature secondPet = state.Allies.First(
				c => c.IsAlive && c.Monster is Monsters.PenguinEmployee2);

			second = secondPet.CurrentHp < firstPet.CurrentHp
					 || (secondPet.CurrentHp == firstPet.CurrentHp
						 && owner.RunState.Rng.CombatTargets.NextBool());
		}
		else
		{
			second = owner.RunState.Rng.CombatTargets.NextBool();
		}

		int variant = second ? SecondEmployee : FirstEmployee;
		int hp = second ? SecondEmployeeHp : FirstEmployeeHp;

		ICombatState combatState = owner.Creature.CombatState;

		// 同一种员工只能有一只：已有同类存活 -> 只回满血，不再召唤。
		Creature? existing = combatState.Allies.FirstOrDefault(c =>
			c.PetOwner == owner
			&& c.IsAlive
			&& c.Monster.GetType() == (variant == 0
				? typeof(Monsters.PenguinEmployee1)
				: typeof(Monsters.PenguinEmployee2)));

		if (existing != null)
		{
			await CreatureCmd.SetMaxHp(existing, hp);
			await CreatureCmd.SetCurrentHp(existing, hp);

			PenguinEmployeePower? alive = existing.GetPower<PenguinEmployeePower>();
			if (alive != null)
			{
				alive.RefreshIntent();
			}
			return;
		}

		// 按员工编号使用各自的 PNG 模型。
		MonsterModel monster = variant == 0
			? ModelDb.Monster<Monsters.PenguinEmployee1>().ToMutable()
			: ModelDb.Monster<Monsters.PenguinEmployee2>().ToMutable();
		Creature pet = combatState.CreateCreature(monster, owner.Creature.Side, null);

		await CreatureCmd.SetMaxHp(pet, hp);
		await CreatureCmd.SetCurrentHp(pet, hp);
		await PlayerCmd.AddPet(pet, owner);

		PenguinEmployeePower? power = await PowerCmd.Apply<PenguinEmployeePower>(
			choiceContext, pet, 1m, owner.Creature, null);

		if (power != null)
		{
			power.Variant = variant;
			power.RefreshIntent();
		}

		// 等原版布局完成后再摆到自定义站位（立刻摆会被随后的布局覆盖）。
		await Cmd.Wait(0.1f);
		Monsters.SummonPositioning.Apply(owner);
	}
}

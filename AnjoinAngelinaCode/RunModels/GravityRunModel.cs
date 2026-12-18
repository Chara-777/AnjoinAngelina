using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AnjoinAngelina.AnjoinAngelinaCode.RunModels;

/// <summary>
/// 重力系统（局外单例）：
/// 1. 战斗开始时给所有敌人与所有玩家初始化「重量」；
/// 2. 每个玩家回合开始时获得 3 点技力。
/// </summary>
[RegisterSingleton]
public sealed class GravityRunModel : RunModel
{
    // 每回合开始时获得的技力。
    private const int LimePerTurn = 3;

    /// <summary>玩家回合开始：每回合获得 3 点技力。</summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (!player.Creature.IsAlive)
        {
            return;
        }

        // 新回合：清空「本回合施加失衡次数」。
        ImbalanceTracker.Reset(player);

        // 技力只属于安洁莉娜：其他角色不自动获得，
        // 只有被卡牌/能力主动送技力时才会有（那时 UI 会显示出来）。
        if (player.Character is not AnjoinAngelinaCharacter)
        {
            return;
        }

        await SecondaryResourceCmd.Gain(player, Lime.LimeId, LimePerTurn);
    }

    public override async Task BeforeCombatStart()
    {
        Lime.ResetTrackers();

        CombatState? combatState = base.CombatState;
        if (combatState == null)
        {
            return;
        }

        PlayerChoiceContext choiceContext = new ThrowingPlayerChoiceContext();

        foreach (Creature enemy in combatState.HittableEnemies)
        {
            if (enemy.GetPower<WeightPower>() != null)
            {
                continue;
            }

            WeightPower? weight = await PowerCmd.Apply<WeightPower>(choiceContext, enemy, 1m, null, null);
            weight?.StaticWeight();
        }

        foreach (Creature creature in combatState.Allies)
        {
            if (!creature.IsPlayer || !creature.IsAlive || creature.GetPower<WeightPower>() != null)
            {
                continue;
            }

            WeightPower? weight = await PowerCmd.Apply<WeightPower>(choiceContext, creature, 1m, null, null);
            weight?.StaticWeight();
        }
    }
}

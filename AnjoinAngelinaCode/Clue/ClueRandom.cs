using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

/// <summary>
/// 随机线索的生成入口。
/// 不经过 CardFactory.GetDistinctForCombat：线索卡是先古稀有度，
/// 那条路径会把它们过滤掉（导致空序列 / 线索发不出来）。
/// </summary>
public static class ClueRandom
{
    public static CardModel? Create(Player player)
    {
        ICombatState? combatState = player.Creature.CombatState;
        if (combatState == null)
        {
            return null;
        }

        List<CardModel> candidates = ModelDb.CardPool<ClueCardPool>()
            .GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
            .ToList();
        if (candidates.Count == 0)
        {
            return null;
        }

        Rng rng = player.RunState.Rng.CombatCardGeneration;
        CardModel canonical = candidates[rng.NextInt(candidates.Count)];
        return combatState.CreateCard(canonical, player);
    }
}

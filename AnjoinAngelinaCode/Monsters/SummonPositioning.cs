using System.Collections.Generic;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Monsters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Monsters;

/// <summary>
/// 召唤物站位（紧凑版）：能天使在召唤者左侧；德克萨斯在右侧第 1 位；雷蛇在右侧第 2 位。
/// 用各模型的实际显示半宽计算，彼此只留很小的空隙。
/// </summary>
public static class SummonPositioning
{
    // 各模型的实际显示半宽（内容宽 × 缩放 ÷ 2）。
    private const float PlayerHalfWidth = 136f;
    private const float Employee1HalfWidth = 100f;
    private const float Employee2HalfWidth = 82f;
    private const float BlackSteelHalfWidth = 73f;

    private const float Gap = 8f;
    private const float VerticalOffset = 10f;

    public static void Apply(Player player)
    {
        NCreature? playerNode = player.Creature.GetCreatureNode();
        if (playerNode == null)
        {
            return;
        }

        ICombatState combatState = player.Creature.CombatState;
        List<Creature> pets = combatState.Allies
            .Where(c => c.PetOwner == player && c.IsAlive)
            .ToList();

        if (pets.Count == 0)
        {
            return;
        }

        float y = playerNode.Position.Y + VerticalOffset;
        float leftEdge = playerNode.Position.X - PlayerHalfWidth - Gap;
        float rightEdge = playerNode.Position.X + PlayerHalfWidth + Gap;

        // 左侧：能天使
        foreach (Creature pet in pets.Where(p => p.Monster is PenguinEmployee1))
        {
            NCreature? node = pet.GetCreatureNode();
            if (node == null)
            {
                continue;
            }

            node.Position = new Godot.Vector2(leftEdge - Employee1HalfWidth, y);
            leftEdge -= Employee1HalfWidth * 2f + Gap;
        }

        // 右侧第 1 位：德克萨斯
        foreach (Creature pet in pets.Where(p => p.Monster is PenguinEmployee2))
        {
            NCreature? node = pet.GetCreatureNode();
            if (node == null)
            {
                continue;
            }

            node.Position = new Godot.Vector2(rightEdge + Employee2HalfWidth, y);
            rightEdge += Employee2HalfWidth * 2f + Gap;
        }
        // 右侧第 2 位：雷蛇
        foreach (Creature pet in pets.Where(p => p.Monster is BlackSteelAllyMonster))
        {
            NCreature? node = pet.GetCreatureNode();
            if (node == null)
            {
                continue;
            }

            node.Position = new Godot.Vector2(rightEdge + BlackSteelHalfWidth, y);
            rightEdge += BlackSteelHalfWidth * 2f + Gap;
        }

    }
}

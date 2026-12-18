using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 给玩家侧召唤物手动挂原版意图（攻击/强化/格挡）。
/// 宠物不会经过怪物回合流程，所以引擎不会自己刷新意图，这里直接操作 NCreature.IntentContainer。
/// </summary>
public static class SummonIntentDisplay
{
    private const float FadeSeconds = 0.2f;

    public static void Show(Creature pet, params AbstractIntent[] intents)
    {
        NCreature? node = pet.GetCreatureNode();
        if (node == null)
        {
            return;
        }

        ICombatState? combatState = pet.CombatState;
        if (combatState == null)
        {
            return;
        }

        Control container = node.IntentContainer;
        ClearChildren(container);

        for (int i = 0; i < intents.Length; i++)
        {
            NIntent nIntent = NIntent.Create(0f);
            container.AddChildSafely(nIntent);
            nIntent.UpdateIntent(
                intents[i],
                combatState.Players.Select(p => p.Creature),
                pet);
        }

        container.Visible = true;

        // 快速淡入（原版 RevealIntents 是 1 秒 + 随机延迟，太慢）。
        container.Modulate = new Color(1f, 1f, 1f, 0f);
        Tween tween = container.CreateTween();
        tween.TweenProperty(container, "modulate:a", 1f, FadeSeconds);
    }

    /// <summary>淡出意图，淡完后清掉图标。</summary>
    public static async Task Hide(Creature pet)
    {
        NCreature? node = pet.GetCreatureNode();
        if (node == null)
        {
            return;
        }

        Control container = node.IntentContainer;
        if (container.GetChildren().OfType<NIntent>().Any() == false)
        {
            return;
        }

        Tween tween = container.CreateTween();
        tween.TweenProperty(container, "modulate:a", 0f, FadeSeconds);

        try
        {
            await Cmd.Wait(FadeSeconds);
        }
        catch (OperationCanceledException)
        {
            // 战斗结束/动作被取消：直接清掉图标，不再等待。
        }

        ClearChildren(container);
    }

    private static void ClearChildren(Control container)
    {
        foreach (Node child in container.GetChildren())
        {
            if (child is NIntent)
            {
                container.RemoveChild(child);
                child.QueueFree();
            }
        }
    }
}

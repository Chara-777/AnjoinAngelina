using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Vfx;

/// <summary>
/// 从天而降的“结构物”：上方三角尖 + 矩形柱体 + 下方三角尖，
/// 从高处直线落到目标头顶，落地闪光后消失。
/// </summary>
public partial class YellowStructureVfx : Node2D
{
    private const float FallHeight = 900f;
    private const float BodyHeight = 150f;
    private const float TipHeight = 46f;
    private const float HalfWidth = 7f;

    private float _fall = 1f;      // 0 = 落地, 1 = 高空
    private float _alpha = 1f;
    private const float TotalHeight = BodyHeight + TipHeight * 2f;

    public static void Spawn(Creature target)
    {
        NCreature? node = target.GetCreatureNode();
        if (node == null)
        {
            return;
        }

        PackedScene scene = GD.Load<PackedScene>(
            "res://AnjoinAngelina/scenes/vfx/YellowStructureVfx.tscn");
        Node2D obj = scene.Instantiate<Node2D>();

        target.GetVfxContainer()?.AddChildSafely(obj);
        obj.GlobalPosition = node.VfxSpawnPosition;
    }

    /// <summary>对每个存活敌人各落一个。</summary>
    public static void SpawnOnAllEnemies(ICombatState combatState)
    {
        foreach (Creature enemy in combatState.HittableEnemies.Where(e => e.IsAlive).ToList())
        {
            Spawn(enemy);
        }
    }

    public override void _Ready()
    {
        ZIndex = 120;
        _alpha = 1f;
        _fall = 1f;

        Tween tween = CreateTween();
        // 直线下落
        tween.TweenMethod(Callable.From<float>(SetFall), 1f, 0f, (float)0.10)
            .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        // 落地后直接淡出
        tween.TweenMethod(Callable.From<float>(SetFade), 1f, 0f, 0.16f);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    private void SetFall(float value)
    {
        _fall = value;
        QueueRedraw();
    }

    private void SetFade(float value)
    {
        _alpha = value;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_alpha <= 0.01f)
        {
            return;
        }

        // 整体沿竖直方向平移（落点仍在原点）
        float y = -FallHeight * _fall;

        Color fill = new(1f, 0.87f, 0.25f, 1f * _alpha);
        Color line = new(1f, 1f, 0.85f, _alpha);

        float half = HalfWidth;
        float topTip = y - TotalHeight;
        float topBase = topTip + TipHeight;
        float bottomBase = topBase + BodyHeight;

        Vector2[] body =
        {
            new(-half, bottomBase),
            new(half, bottomBase),
            new(half, topBase),
            new(-half, topBase),
        };
        Vector2[] topTriangle =
        {
            new(-half, topBase),
            new(half, topBase),
            new(0f, topTip),
        };
        Vector2[] bottomTriangle =
        {
            new(-half, bottomBase),
            new(half, bottomBase),
            new(0f, bottomBase + TipHeight),
        };

        DrawColoredPolygon(body, fill);
        DrawColoredPolygon(topTriangle, fill);
        DrawColoredPolygon(bottomTriangle, fill);

        // 轮廓
        DrawPolyline(new[] { body[0], body[1], body[2], body[3], body[0] }, line, 2f);
        DrawPolyline(new[] { topTriangle[0], topTriangle[1], topTriangle[2], topTriangle[0] }, line, 2f);
        DrawPolyline(new[] { bottomTriangle[0], bottomTriangle[1], bottomTriangle[2], bottomTriangle[0] }, line, 2f);
    }
}

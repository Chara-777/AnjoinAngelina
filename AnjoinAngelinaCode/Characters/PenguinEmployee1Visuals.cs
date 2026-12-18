using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Characters;

/// <summary>
/// 企鹅物流员工 1 号的召唤物模型：能天使 PNG 序列帧。
/// 场景：res://AnjoinAngelina/scenes/pets/PenguinEmployee1Visuals.tscn
/// </summary>
public partial class PenguinEmployee1Visuals : NCreatureVisuals
{
    private AnimatedSprite2D? _sprite;

    public override void _Ready()
    {
        base._Ready();

        _sprite = GetNodeOrNull<AnimatedSprite2D>("%AnimatedSprite2D")
                  ?? GetNodeOrNull<Node2D>("%Visuals")?.GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");

        Play("idle");
    }

    /// <summary>播放动画：idle / attack / hit / die。</summary>
    public void Play(string animation)
    {
        if (_sprite == null || !_sprite.SpriteFrames.HasAnimation(animation))
        {
            return;
        }

        _sprite.Play(animation);

        if (animation != "idle" && animation != "die")
        {
            ScheduleIdle(animation);
        }
    }

    private async void ScheduleIdle(string animation)
    {
        if (_sprite == null || !IsInsideTree())
        {
            return;
        }

        float speed = (float)_sprite.SpriteFrames.GetAnimationSpeed(animation);
        int count = _sprite.SpriteFrames.GetFrameCount(animation);
        float seconds = speed > 0f ? count / speed : 0.3f;

        await ToSignal(GetTree().CreateTimer(Mathf.Max(seconds, 0.05f)), SceneTreeTimer.SignalName.Timeout);

        if (!IsInstanceValid(_sprite))
        {
            return;
        }

        if (_sprite.Animation == "idle" || _sprite.Animation == "die")
        {
            return;
        }

        if (_sprite.SpriteFrames.HasAnimation("idle"))
        {
            _sprite.Play("idle");
        }
    }
}

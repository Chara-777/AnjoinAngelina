using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Characters;

/// <summary>
/// 黑钢盟友（雷蛇）的召唤物模型：PNG 序列帧。
/// 受击分为两段：hit_prep（回合内第一次）/ hit（之后每次）。
/// </summary>
public partial class BlackSteelVisuals : NCreatureVisuals
{
    private AnimatedSprite2D? _sprite;

    public override void _Ready()
    {
        base._Ready();

        _sprite = GetNodeOrNull<AnimatedSprite2D>("%AnimatedSprite2D");
        Play("idle");
    }

    /// <summary>播放动画：idle / hit_prep / hit / die。</summary>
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

    /// <summary>受到伤害时播放受击：第一次播 hit_prep，之后播 hit。</summary>
    public void PlayHurt(bool firstTimeThisTurn)
    {
        Play(firstTimeThisTurn ? "hit_prep" : "hit");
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

using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Characters;

/// <summary>
/// 企鹅物流员工 1 号（能天使·午夜邮差）的 Spine 骨骼模型。
/// 动作：Start（入场）/ Idle / Attack / Die。
/// </summary>
public partial class PenguinEmployee1SpineVisuals : NCreatureVisuals
{
    private const float StartDuration = 1.0f;
    private const float AttackDuration = 1.0f;

    public override void _Ready()
    {
        base._Ready();
        Play("start");
    }

    /// <summary>播放动画：start / idle / attack / hit / die。</summary>
    public void Play(string animation)
    {
        if (SpineBody == null)
        {
            return;
        }

        string spineName = animation switch
        {
            "start" => "Start",
            "attack" => "Attack",
            "hit" => "Attack",
            "die" => "Die",
            _ => "Idle",
        };

        bool loop = spineName == "Idle";
        SpineAnimation.SetAnimation(spineName, loop);

        if (spineName == "Start")
        {
            ReturnToIdleAfter(StartDuration);
        }
        else if (spineName == "Attack")
        {
            ReturnToIdleAfter(AttackDuration);
        }
    }

    private async void ReturnToIdleAfter(float seconds)
    {
        await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

        if (!IsInsideTree() || SpineBody == null)
        {
            return;
        }

        Play("idle");
    }
}

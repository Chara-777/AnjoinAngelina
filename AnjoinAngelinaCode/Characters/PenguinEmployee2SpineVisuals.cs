using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Characters;

/// <summary>
/// 企鹅物流员工 2 号（德克萨斯）的 Spine 骨骼模型。
/// 动作：Start（入场）/ Idle / Attack_Start / Attack_Loop / Attack_End / Skill / Die。
/// </summary>
public partial class PenguinEmployee2SpineVisuals : NCreatureVisuals
{
    private const float StartDuration = 1.0f;
    private const float AttackDuration = 1.0f;
    private const float SkillDuration = 2.17f;
    private const float AttackEndDuration = 0.5f;

    public override void _Ready()
    {
        base._Ready();
        Play("start");
    }

    /// <summary>播放动画：start / idle / attack / special / hit / die。</summary>
    public void Play(string animation)
    {
        if (SpineBody == null)
        {
            return;
        }

        string spineName = animation switch
        {
            "start" => "Start",
            "attack" => "Attack_Loop",
            "special" => "Skill",
            "hit" => "Attack_End",
            "die" => "Die",
            _ => "Idle",
        };

        bool loop = spineName == "Idle";
        SpineAnimation.SetAnimation(spineName, loop);

        if (spineName == "Start")
        {
            ReturnToIdleAfter(StartDuration);
        }
        else if (spineName == "Attack_Loop")
        {
            ReturnToIdleAfter(AttackDuration);
        }
        else if (spineName == "Skill")
        {
            ReturnToIdleAfter(SkillDuration);
        }
        else if (spineName == "Attack_End")
        {
            ReturnToIdleAfter(AttackEndDuration);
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

using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Characters;

/// <summary>
/// 黑钢盟友（雷蛇）的 Spine 骨骼模型。
/// 场景里 Visuals 本身就是 SpineSprite，NCreatureVisuals 会自动识别为 Spine 模型。
/// 直接 SetAnimation 后骨架不会自己回待机，所以非循环动作要自己计时切回 Idle。
/// </summary>
public partial class BlackSteelAllySpineVisuals : NCreatureVisuals
{
    private const float StartDuration = 1.0f;
    private const float SkillDuration = 0.87f;
    private const float SkillDownDuration = 0.87f;

    public override void _Ready()
    {
        base._Ready();
        Play("start");
    }

    /// <summary>播放动画：start / idle / attack / special / hit / hit_prep / die。</summary>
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
            "hit" => "Skill",
            "hit_prep" => "Skill_Down",
            "die" => "Die",
            _ => "Idle",
        };

        bool loop = spineName == "Idle" || spineName == "Attack_Loop";
        SpineAnimation.SetAnimation(spineName, loop);

        if (spineName == "Start")
        {
            ReturnToIdleAfter(StartDuration);
        }
        else if (spineName == "Skill")
        {
            ReturnToIdleAfter(SkillDuration);
        }
        else if (spineName == "Skill_Down")
        {
            ReturnToIdleAfter(SkillDownDuration);
        }
    }

    /// <summary>受到伤害时播放受击动画。</summary>
    public void PlayHurt(bool firstTimeThisTurn)
    {
        Play(firstTimeThisTurn ? "hit_prep" : "hit");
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

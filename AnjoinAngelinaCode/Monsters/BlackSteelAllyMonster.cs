using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AnjoinAngelina.AnjoinAngelinaCode.Monsters;

/// <summary>黑钢盟友（雷蛇 Spine 骨骼模型）。</summary>
[RegisterMonster]
public class BlackSteelAllyMonster : MonsterModel
{
    public override int MinInitialHp => 1;

    public override int MaxInitialHp => 1;

    // 阵亡动画（Die）约 1 秒：等待播完再让引擎移除节点。
    public override float DeathAnimLengthOverride => 1.1f;

    public override bool ShouldFadeAfterDeath => true;

    protected override string VisualsPath =>
        "res://AnjoinAngelina/scenes/pets/BlackSteelAllySpineVisuals.tscn";

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState idle = new("NOTHING_MOVE", (_) => Task.CompletedTask);
        idle.FollowUpState = idle;
        return new MonsterMoveStateMachine(new List<MonsterState> { idle }, idle);
    }

    /// <summary>雷蛇骨骼的动画名：Idle / Attack_Loop / Skill / Skill_Down / Die。</summary>
    public override CreatureAnimator GenerateAnimator(MegaSprite controller)
    {
        AnimState idle = new("Idle", isLooping: true);
        AnimState attack = new("Attack_Loop", isLooping: true);
        AnimState hurt = new("Skill");
        AnimState die = new("Die");

        attack.NextState = idle;
        hurt.NextState = idle;

        CreatureAnimator animator = new(idle, controller);
        animator.AddAnyState("Attack", attack);
        animator.AddAnyState("Hit", hurt);
        animator.AddAnyState("Dead", die);
        return animator;
    }
}

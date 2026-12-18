using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AnjoinAngelina.AnjoinAngelinaCode.Monsters;

/// <summary>企鹅物流员工 2 号（德克萨斯 PNG 模型）。</summary>
[RegisterMonster]
public class PenguinEmployee2 : MonsterModel
{
    public override int MinInitialHp => 1;

    public override int MaxInitialHp => 1;

    // 阵亡动画（die）约 1 秒：等待播完再让引擎移除节点。
    public override float DeathAnimLengthOverride => 1.1f;

    public override bool ShouldFadeAfterDeath => true;

    protected override string VisualsPath =>
        "res://AnjoinAngelina/scenes/pets/PenguinEmployee2SpineVisuals.tscn";

    public override CreatureAnimator GenerateAnimator(MegaSprite controller)
    {
        AnimState idle = new("Idle", isLooping: true);
        AnimState attack = new("Attack_Loop", isLooping: true);
        AnimState skill = new("Skill");
        AnimState hit = new("Attack_End");
        AnimState die = new("Die");
        attack.NextState = idle;
        skill.NextState = idle;

        CreatureAnimator animator = new(idle, controller);
        animator.AddAnyState("Attack", attack);
        animator.AddAnyState("Hit", hit);
        hit.NextState = idle;
        animator.AddAnyState("Dead", die);
        return animator;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState idle = new("NOTHING_MOVE", (_) => Task.CompletedTask);
        idle.FollowUpState = idle;
        return new MonsterMoveStateMachine(new List<MonsterState> { idle }, idle);
    }
}

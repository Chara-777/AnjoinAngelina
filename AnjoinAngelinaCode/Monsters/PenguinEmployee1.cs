using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AnjoinAngelina.AnjoinAngelinaCode.Monsters;

/// <summary>企鹅物流员工 1 号（能天使·午夜邮差 PNG 模型）。</summary>
[RegisterMonster]
public class PenguinEmployee1 : MonsterModel
{
    public override int MinInitialHp => 1;

    public override int MaxInitialHp => 1;

    // 阵亡动画（die）约 1 秒：等待播完再让引擎移除节点。
    public override float DeathAnimLengthOverride => 1.1f;

    public override bool ShouldFadeAfterDeath => true;

    protected override string VisualsPath =>
        "res://AnjoinAngelina/scenes/pets/PenguinEmployee1SpineVisuals.tscn";

    public override CreatureAnimator GenerateAnimator(MegaSprite controller)
    {
        AnimState idle = new("Idle", isLooping: true);
        AnimState attack = new("Attack");
        AnimState die = new("Die");
        attack.NextState = idle;

        CreatureAnimator animator = new(idle, controller);
        animator.AddAnyState("Attack", attack);
        animator.AddAnyState("Hit", attack);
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

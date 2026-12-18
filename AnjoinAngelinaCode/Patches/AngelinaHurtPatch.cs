using AnjoinAngelina.Characters;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Patches;

/// <summary>
/// 安洁莉娜骨骼没有受击动作：用 Die 前段做受击。
///   第一次受击：0 → 0.37s 播放后仰；
///   连续受击：直接跳到 0.37s 的姿势（不播放过渡，避免多段攻击太快看不清）；
///   停手 0.514 秒后：0.37 → 0 倒放复位，再切回 Idle。
/// 死亡不受影响。
/// </summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature.SetAnimationTrigger))]
public static class AngelinaHurtPatch
{
    private const float AnimFreeze = 0.37f;
    private const float AnimRewindNear = 0.33f;
    private const float ForwardScale = 0.70f;
    private const float ReverseScale = -0.60f;
    private const float RecoverSeconds = 0.514f;

    private static double _lastHitAt = -99.0;
    private static bool _loopRunning;
    private static bool _reversing;

    [HarmonyPrefix]
    public static bool Prefix(NCreature __instance, string trigger)
    {
        if (__instance?.Entity?.Player?.Character is not AnjoinAngelinaCharacter)
        {
            return true;
        }

        if (trigger == "Dead")
        {
            _loopRunning = false;
            _reversing = false;
            _lastHitAt = -99.0;

            if (__instance.Visuals != null && __instance.Visuals.HasSpineAnimation)
            {
                __instance.Visuals.SpineAnimation.SetTimeScale(1f);
            }

            return true;
        }

        if (trigger != "Hit")
        {
            return true;
        }

        if (__instance.Visuals == null || !__instance.Visuals.HasSpineAnimation)
        {
            return true;
        }

        SpineAnimationAccess spine = __instance.Visuals.SpineAnimation;
        _lastHitAt = Time.GetTicksMsec() / 1000.0;

        if (!_loopRunning)
        {
            // 第一次受击：完整播放 0 → 0.37s。
            spine.SetAnimation("Die", false);
            spine.GetCurrentTrack()?.SetTimeScale(ForwardScale);
            _reversing = false;
            _loopRunning = true;
            Watch(__instance);
            return false;
        }

        // 连续受击：跳回 0.33s 再快速播到 0.37s（约 0.06 秒的小抽动）。
        _reversing = false;
        MegaTrackEntry? track = spine.GetCurrentTrack();
        if (track != null)
        {
            track.SetTrackTime(AnimRewindNear);
            track.SetTimeScale(ForwardScale);
        }

        return false;
    }

    private static async void Watch(NCreature creature)
    {
        while (true)
        {
            await creature.ToSignal(creature.GetTree().CreateTimer(0.02f), SceneTreeTimer.SignalName.Timeout);

            if (!GodotObject.IsInstanceValid(creature) || creature.Visuals == null || !creature.Visuals.HasSpineAnimation)
            {
                _loopRunning = false;
                return;
            }

            if (creature.Entity == null || creature.Entity.IsDead)
            {
                _loopRunning = false;
                _reversing = false;
                creature.Visuals.SpineAnimation.SetTimeScale(1f);
                return;
            }

            SpineAnimationAccess spine = creature.Visuals.SpineAnimation;
            MegaTrackEntry? track = spine.GetCurrentTrack();
            if (track == null)
            {
                _loopRunning = false;
                return;
            }

            double now = Time.GetTicksMsec() / 1000.0;
            float time = track.GetTrackTime();

            if (_reversing)
            {
                if (time <= 0.01f)
                {
                    spine.SetAnimation("Idle", true);
                    _reversing = false;
                    _loopRunning = false;
                    return;
                }

                continue;
            }

            if (time >= AnimFreeze)
            {
                track.SetTrackTime(AnimFreeze);
                track.SetTimeScale(0f);

                if (now - _lastHitAt >= RecoverSeconds)
                {
                    _reversing = true;
                    track.SetTimeScale(ReverseScale);
                }
            }
        }
    }
}

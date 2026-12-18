using System.Collections.Generic;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Monsters;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Patches;

/// <summary>
/// 召唤物的血条平时隐藏，只有鼠标移到召唤物身上时才显示。
/// </summary>
[HarmonyPatch(typeof(NCreature), "_Ready")]
public static class PetHealthBarHoverPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance)
    {
        if (__instance.Entity?.Monster is not (PenguinEmployee1 or PenguinEmployee2 or BlackSteelAllyMonster))
        {
            return;
        }

        NCreatureStateDisplay? healthBar = __instance.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar");
        if (healthBar == null)
        {
            return;
        }

        healthBar.Visible = false;

        Control? hitbox = __instance.Hitbox;
        if (hitbox == null)
        {
            return;
        }

        hitbox.MouseEntered += () =>
        {
            if (GodotObject.IsInstanceValid(healthBar))
            {
                healthBar.Visible = true;
            }
        };

        hitbox.MouseExited += () =>
        {
            if (GodotObject.IsInstanceValid(healthBar))
            {
                healthBar.Visible = false;
            }
        };
    }
}

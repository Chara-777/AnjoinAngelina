using System.Collections.Generic;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Monsters;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace AnjoinAngelina.AnjoinAngelinaCode.Patches;

/// <summary>
/// 原版布局跑完后，用统一的紧凑站位重新摆放本地玩家的召唤物。
/// </summary>
[HarmonyPatch(typeof(NCombatRoom), nameof(NCombatRoom.PositionPlayersAndPets))]
public static class SummonPositionPatch
{
    [HarmonyPostfix]
    public static void Postfix(List<NCreature> creatureNodes)
    {
        NCreature? me = creatureNodes.FirstOrDefault(c => c.Entity.IsPlayer && LocalContext.IsMe(c.Entity));
        if (me?.Entity.Player == null)
        {
            return;
        }

        if (creatureNodes.Any(c => c.Entity.PetOwner == me.Entity.Player))
        {
            SummonPositioning.Apply(me.Entity.Player);
        }
    }
}

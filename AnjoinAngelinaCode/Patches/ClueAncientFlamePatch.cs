using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace AnjoinAngelina.AnjoinAngelinaCode.Patches;

/// <summary>
/// 线索 1~7：隐藏先古卡顶部蓝火。
/// </summary>
[HarmonyPatch(typeof(NCard), "UpdatePortrait")]
internal static class ClueAncientFlamePatch
{
    private static bool IsClueCard(CardModel? card)
    {
        return card is ClueOne or ClueTwo or ClueThree or ClueFour or ClueFive or ClueSix or ClueSeven;
    }

    [HarmonyPostfix]
    private static void Postfix(NCard __instance)
    {
        if (!IsClueCard(__instance.Model))
        {
            return;
        }

        HideFlames(__instance);
    }

    private static void HideFlames(Node node)
    {
        foreach (Node child in node.GetChildren())
        {
            string name = child.Name.ToString().ToLowerInvariant();
            bool isParticle = child is GpuParticles2D or CpuParticles2D;
            bool looksLikeFlame = name.Contains("flame") || name.Contains("fire") || name.Contains("glow");

            if ((isParticle || looksLikeFlame) && child is CanvasItem canvasItem)
            {
                canvasItem.Visible = false;
            }
            else
            {
                HideFlames(child);
            }
        }
    }

}

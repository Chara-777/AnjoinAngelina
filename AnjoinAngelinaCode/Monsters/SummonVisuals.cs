using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AnjoinAngelina.AnjoinAngelinaCode.Monsters;

/// <summary>给 PNG 序列帧召唤物播放动画的辅助方法。</summary>
public static class SummonVisuals
{
    public static void Play(Creature pet, string animation)
    {
        NCreature? node = pet.GetCreatureNode();
        NCreatureVisuals? visuals = node?.Visuals;

        switch (visuals)
        {
            case PenguinEmployee1Visuals employee1:
                employee1.Play(animation);
                break;
            case PenguinEmployee2Visuals employee2:
                employee2.Play(animation);
                break;
            case PenguinEmployee1SpineVisuals employee1Spine:
                employee1Spine.Play(animation);
                break;
            case PenguinEmployee2SpineVisuals employee2Spine:
                employee2Spine.Play(animation);
                break;
            case BlackSteelVisuals blackSteel:
                blackSteel.Play(animation);
                break;
            case BlackSteelAllySpineVisuals spine:
                spine.Play(animation);
                break;
        }
    }

    public static void PlayHurt(Creature pet, bool firstTimeThisTurn)
    {
        NCreature? node = pet.GetCreatureNode();
        NCreatureVisuals? visuals = node?.Visuals;

        if (visuals is BlackSteelVisuals blackSteel)
        {
            blackSteel.PlayHurt(firstTimeThisTurn);
            return;
        }

        if (visuals is BlackSteelAllySpineVisuals spine)
        {
            spine.PlayHurt(firstTimeThisTurn);
            return;
        }

        Play(pet, "hit");
    }
}

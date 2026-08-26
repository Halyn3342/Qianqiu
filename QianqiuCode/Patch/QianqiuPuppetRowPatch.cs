#nullable enable
using System.Collections.Generic;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 傀儡（奥斯提宠物）纵向排开：原版对 Osty 会提前 return，不参与宠物排布逻辑，导致多个傀儡叠在一个位置。
/// 在 NCombatRoom.AddCreature 之后，把玩家的奥斯提宠物按索引向下错位，排成 1 列。
/// </summary>
[HarmonyPatch(typeof(NCombatRoom), "AddCreature")]
public static class QianqiuPuppetRowPatch
{
    public static void Postfix(NCombatRoom __instance, Creature creature)
    {
        if (creature.PetOwner == null || !(creature.Monster is Osty))
        {
            return;
        }
        List<Creature>? pets = creature.PetOwner.PlayerCombatState?.Pets.Where(p => p.Monster is Osty).ToList();
        if (pets == null || pets.Count < 2)
        {
            return;
        }
        NCreature? playerNode = __instance.GetCreatureNode(creature.PetOwner.Creature);
        if (playerNode == null)
        {
            return;
        }
        List<NCreature> nodes = new();
        foreach (Creature p in pets)
        {
            NCreature? n = __instance.GetCreatureNode(p);
            if (n != null)
            {
                nodes.Add(n);
            }
        }
        const float spacing = 70f;
        Vector2 basePos = playerNode.GlobalPosition;
        for (int i = 0; i < nodes.Count; i++)
        {
            nodes[i].GlobalPosition = new Vector2(basePos.X - 30f, basePos.Y + 10f + i * spacing);
        }
    }
}

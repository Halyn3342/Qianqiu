#nullable enable
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;
using System.Collections.Generic;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 建筑师结局对话：为千机角色注册 3 组对话（第 1/2 次通关 + 第 3 次及以后可重复）。
/// 原版 TheArchitect 只在 CharacterDialogues 里注册原版角色，千机不在其中时
/// GetValidDialogues 返回空 → 随机抽取空列表导致结局卡死、只能手动结束游戏。
/// 台词在 ancients 表：THE_ARCHITECT.talk.MOENEGIMOD-QIANQIU.{组}-{行}[r].ancient/.char/.next
/// </summary>
[HarmonyPatch(typeof(TheArchitect), "get_DialogueSet")]
public static class QianqiuArchitectDialoguePatch
{
    public static void Postfix(TheArchitect __instance, ref AncientDialogueSet __result)
    {
        const string charEntry = "MOENEGIMOD-QIANQIU";
        if (__result.CharacterDialogues.ContainsKey(charEntry))
        {
            return;
        }
        // 每组 3 行（构造函数参数数量 = 行数；空串 = 该行无音效）。
        // VisitIndex：0/1 = 第 1/2 次见建筑师；2（带 r，可重复）= 第 3 次及以后。
        // EndAttackers = Both：对话结束收尾有千机攻击 + 建筑师还手动画（与原版铁甲战士一致）。
        IReadOnlyList<AncientDialogue> dialogues =
        [
            new AncientDialogue("", "", "") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
            new AncientDialogue("", "", "") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
            new AncientDialogue("", "", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both }
        ];
        __result.CharacterDialogues[charEntry] = dialogues;
        for (int i = 0; i < dialogues.Count; i++)
        {
            dialogues[i].PopulateLines("THE_ARCHITECT", charEntry, i);
        }
    }
}

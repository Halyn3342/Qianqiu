#nullable enable
using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 卡牌说明前置"黑爪"：对任何黑爪牌（静态 IShadowTouched 或运行时附魔）在卡面描述顶部显示 [purple]黑爪[/purple]。
/// 若描述里已经带"黑爪"（老牌自带）则不重复。
/// <para>
/// 注意：GetDescriptionForPile 对图鉴/预览中的 canonical 卡牌也会被调用，而 canonical 实例访问
/// <see cref="CardModel.Owner"/> 会抛 CanonicalModelException。因此先用静态接口判断，
/// 需要 Owner 的运行时判定放在 try 里，任何异常都静默跳过（canonical 卡本来也没有运行时附魔状态）。
/// </para>
/// </summary>
[HarmonyPatch(typeof(CardModel), "GetDescriptionForPile", new Type[] { typeof(PileType), typeof(Creature) })]
public static class QianqiuShadowDescriptionPatch
{
    public static void Postfix(CardModel __instance, ref string __result)
    {
        if (__result == null)
        {
            return;
        }
        try
        {
            bool isShadow = __instance is IShadowTouched;
            if (!isShadow)
            {
                Creature? owner;
                try
                {
                    owner = __instance.Owner?.Creature;
                }
                catch
                {
                    return;
                }
                if (owner == null || !QianqiuShadow.IsShadowTouched(__instance, owner))
                {
                    return;
                }
            }
            if (!__result.Contains("[purple]黑爪[/purple]"))
            {
                __result = "[purple]黑爪[/purple]。\n" + __result;
            }
        }
        catch
        {
            // canonical 或字段未就绪时静默跳过，避免影响所有卡的描述。
        }
    }
}

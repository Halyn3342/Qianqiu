#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 黑爪机制悬浮说明：任何黑爪牌（静态 IShadowTouched、运行时被附魔、黑化形态攻击牌）
/// 的 HoverTips 都统一附加一个"黑爪"说明提示（消耗 + 法力等效替代能量），
/// 与"看穿"等机制提示一样悬浮在卡牌描述之外。
/// <para>
/// 注意：HoverTips getter 对图鉴/预览中的 canonical 卡牌也会被调用，此时访问
/// <see cref="CardModel.Owner"/> 会抛 <c>CanonicalModelException</c>。
/// 因此这里先按静态接口 <see cref="IShadowTouched"/> 判断（canonical 安全），
/// 需要 Owner 的运行时判定放在 try 里，任何异常都静默跳过，绝不影响其它牌的悬浮窗。
/// </para>
/// </summary>
[HarmonyPatch(typeof(CardModel), "get_HoverTips")]
public static class QianqiuShadowHoverTipPatch
{
    internal static readonly HoverTip _tip = new(
        new LocString("static_hover_tips", "QIANQIU_BLACK_CLAW.title"),
        new LocString("static_hover_tips", "QIANQIU_BLACK_CLAW.description"));

    public static void Postfix(CardModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        try
        {
            bool isShadow = __instance is IShadowTouched;
            if (!isShadow)
            {
                // 需要 Owner 判定（运行时附魔 / 黑化形态）。canonical 实例取 Owner 会抛异常，
                // 捕获后按"非黑爪"处理（图鉴/预览本来也没有运行时附魔状态）。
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

            List<IHoverTip> list = __result.ToList();
            // 已有同 Id 提示（如重复 patch）则不重复加。
            if (!list.Any(t => t.Id == _tip.Id))
            {
                list.Add(_tip);
            }
            __result = list;
        }
        catch
        {
            // 任何异常都静默跳过，避免影响所有卡牌的悬浮窗。
        }
    }
}

/// <summary>
/// 黑爪机制悬浮说明（遗物侧）：描述里提到"黑爪"的遗物（如捏造）hover 时，
/// 也附加同样的机制说明提示，与卡牌侧保持一致。
/// </summary>
[HarmonyPatch(typeof(RelicModel), "get_HoverTips")]
public static class QianqiuRelicShadowHoverTipPatch
{
    public static void Postfix(RelicModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        try
        {
            // 描述里含"黑爪"即视为黑爪相关遗物（当前仅捏造）。
            if (!__instance.DynamicDescription.GetFormattedText().Contains("黑爪"))
            {
                return;
            }
            List<IHoverTip> list = __result.ToList();
            if (!list.Any(t => t.Id == QianqiuShadowHoverTipPatch._tip.Id))
            {
                list.Add(QianqiuShadowHoverTipPatch._tip);
            }
            __result = list;
        }
        catch
        {
            // 遗物描述获取失败时静默跳过。
        }
    }
}

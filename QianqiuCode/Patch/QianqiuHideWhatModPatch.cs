#nullable enable
using System;
using System.Reflection;
using BaseLib.Utils;
using HarmonyLib;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 隐藏 BaseLib「WhatMod」给本 mod 内容加的"来源 mod"标注（即名牌下方那句 MoeNegiMod）。
/// 只拦截"类型程序集 = 本 mod 程序集"的内容，返回空字符串（即不显示来源角标）；
/// 其它类型（含其他依赖 BaseLib 的模组）走原逻辑，完全不受影响。
/// 注意：WhatMod 仅用于显示"内容属于哪个 mod"的角标；内容的名字/描述走本地化系统，与本补丁无关。
/// </summary>
[HarmonyPatch(typeof(WhatMod), "FindModName", new Type[] { typeof(Type) })]
public static class QianqiuHideWhatModPatch
{
    private static readonly Assembly QianqiuAssembly = typeof(global::Qianqiu.MainFile).Assembly;

    public static bool Prefix(Type type, ref string __result)
    {
        if (type != null && type.Assembly == QianqiuAssembly)
        {
            __result = "千秋"; // 本 mod 内容显示"千秋"（原为 MoeNegiMod），并保留名字排布位置
            return false; // 跳过原方法
        }
        return true; // 其它类型走原逻辑（其它 BaseLib 模组不受影响）
    }
}

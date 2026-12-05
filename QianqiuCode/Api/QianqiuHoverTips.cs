using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace MoeNegiMod.Qianqiu.Api;

/// <summary>
/// 新机制的静态悬浮说明（文本在 localization/zhs/static_hover_tips.json）。
/// 写法同 QianqiuShadowHoverTipPatch 中的黑爪说明。
/// </summary>
public static class QianqiuHoverTips
{
    /// <summary>预知 N：查看抽牌堆顶部 N 张，把任意张放入弃牌堆。</summary>
    public static readonly HoverTip Foresight = new(
        new LocString("static_hover_tips", "QIANQIU_FORESIGHT.title"),
        new LocString("static_hover_tips", "QIANQIU_FORESIGHT.description"));

    /// <summary>满溢：打出时法力已满则触发额外效果。</summary>
    public static readonly HoverTip Overflow = new(
        new LocString("static_hover_tips", "QIANQIU_OVERFLOW.title"),
        new LocString("static_hover_tips", "QIANQIU_OVERFLOW.description"));

    /// <summary>识破意图：根据目标本回合是否要攻击产生不同效果。</summary>
    public static readonly HoverTip ReadIntent = new(
        new LocString("static_hover_tips", "QIANQIU_READ_INTENT.title"),
        new LocString("static_hover_tips", "QIANQIU_READ_INTENT.description"));
}

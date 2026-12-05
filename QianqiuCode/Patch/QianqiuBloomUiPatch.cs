#nullable enable
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MoeNegiMod.Qianqiu.Powers;
using System;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 绽放：血条上显示临时生命值（"HP/HP +N"，位于生命值右侧，颜色 #3ec5ce）。
/// <para>
/// 注意：RefreshValues 会在大量时机被调用（抽/弃牌、回合切换、格挡变化、生物血条刷新等），
/// 而 _hpLabel / _creature 是反射读取的私有字段，某些情况下（血条节点尚未就绪、反射取值失败等）
/// 可能为 null。这里统一做判空 + try/catch，任何异常都静默跳过，避免因一个状态牌/血条刷新而崩溃。
/// </para>
/// <para>
/// 修复"呼唤吸收后 +N 不刷新"：宿主节点 TempHpBarNode（每帧刷新 +N 与青色条）原来只在
/// RefreshForeground 时挂载，若该事件从未触发（玩家没有毒/灼烧等前景效果时）则宿主不存在，
/// 每帧刷新逻辑不运行 → 呼唤（回合结束 Unblockable 6 点伤害）被临时生命吸收后 HP 不变、
/// RefreshValues 不触发 → +N 保持旧值（数值错误）。这里在 RefreshValues 里也确保宿主挂载，
/// 使每帧刷新必然生效。
/// </para>
/// </summary>
[HarmonyPatch(typeof(NHealthBar), "RefreshValues")]
public static class BloomHpLabelPatch
{
    private static readonly Color _tempHpColor = new Color("3ec5ce");

    public static void Postfix(NHealthBar __instance)
    {
        try
        {
            Creature? creature = (Creature?)AccessTools.Field(typeof(NHealthBar), "_creature").GetValue(__instance);
            if (creature == null)
            {
                return;
            }

            // 确保每帧刷新宿主存在（根治"吸收伤害后 +N 不刷新"）
            TempHpBarNode.EnsureAttached(__instance, creature);

            int temp = creature.GetPowerAmount<QianqiuBloomPower>();
            MegaLabel? hpLabel = AccessTools.Field(typeof(NHealthBar), "_hpLabel").GetValue(__instance) as MegaLabel;
            if (hpLabel == null)
            {
                return;
            }

            Label? label = __instance.GetNodeOrNull<Label>("TempHpLabel");
            if (temp > 0)
            {
                if (label == null)
                {
                    label = new Label();
                    label.Name = "TempHpLabel";
                    __instance.AddChild(label);
                }
                label.Visible = true;
                label.Text = $"+{temp}";
                label.AddThemeColorOverride("font_color", _tempHpColor);
                label.AddThemeColorOverride("font_outline_color", new Color("003322"));
                label.AddThemeConstantOverride("outline_size", 4);
                label.GlobalPosition = hpLabel.GlobalPosition + new Vector2(hpLabel.Size.X + 6f, hpLabel.Size.Y * 0.5f - label.Size.Y * 0.5f);
            }
            else if (label != null)
            {
                label.Visible = false;
            }
        }
        catch
        {
            // 血条字段/节点尚未就绪或类型不符时静默跳过，避免反射取值或判空不当导致崩溃。
        }
    }
}

/// <summary>
/// 绽放：临时生命值超过生命条长度时，按比例额外扩展血条容器长度。
/// </summary>
[HarmonyPatch(typeof(NHealthBar), "SetHpBarContainerSizeWithOffsetsImmediately")]
public static class BloomHpBarExtendPatch
{
    public static void Postfix(NHealthBar __instance)
    {
        try
        {
            Creature? creature = (Creature?)AccessTools.Field(typeof(NHealthBar), "_creature").GetValue(__instance);
            int temp = creature?.GetPowerAmount<QianqiuBloomPower>() ?? 0;
            if (creature == null || temp <= 0 || temp <= creature.MaxHp)
            {
                return;
            }
            if (__instance.HpBarContainer == null)
            {
                return;
            }
            float baseWidth = __instance.HpBarContainer.Size.X;
            float maxFgWidth = baseWidth - 10f;
            float extra = (float)(temp - creature.MaxHp) / Math.Max(1, creature.MaxHp) * maxFgWidth;
            __instance.HpBarContainer.Size = new Vector2(baseWidth + extra, __instance.HpBarContainer.Size.Y);
        }
        catch
        {
            // 血条尚未就绪时静默跳过。
        }
    }
}

/// <summary>
/// 绽放：临时生命段——复制原版毒前景节点（poisonForeground.Duplicate），复用其贴图/九宫格/垂直布局；
/// 宽度用原版 GetFgWidth 算法；用 Offset 从血条末端向左填充。仿照海克斯「灼烧」。
/// 宿主节点每帧驱动（临时生命吸收伤害时 HP 不变、血条不刷新，需每帧更新）。
/// </summary>
public sealed partial class TempHpBarNode : Control
{
    public NHealthBar? Bar;
    public Creature? Creature;

    /// <summary>
    /// 把每帧刷新宿主挂到血条上（若已存在则复用），并绑定生物。
    /// 由 RefreshValues 与 RefreshForeground 两个 patch 共用，确保宿主必然存在。
    /// </summary>
    public static void EnsureAttached(NHealthBar bar, Creature creature)
    {
        TempHpBarNode? node = bar.GetNodeOrNull<TempHpBarNode>("QianqiuTempHpHost");
        if (node == null)
        {
            node = new TempHpBarNode();
            node.Name = "QianqiuTempHpHost";
            bar.AddChild(node);
            bar.MoveChild(node, 0);
        }
        node.Bar = bar;
        node.Creature = creature;
    }

    private Control? _clone;
    private static FieldInfo? _hpLabelField;
    private static FieldInfo? _poisonField;
    private static MethodInfo? _getFgWidth;
    private static readonly Color _color = new Color("3ec5ce");

    public override void _Process(double delta)
    {
        if (Bar == null || Creature == null || !IsInstanceValid(Bar) || !IsInsideTree())
        {
            return;
        }
        try
        {
            // 血条右侧的临时生命数值（"+N"）。
            // 根因：临时生命吸收伤害时，生物当前 HP 不变、血条不触发 RefreshValues 刷新，
            // 之前只在 RefreshValues 的 Patch 里写一次文本，导致吸收伤害后 "+N" 保持旧值（数值错误）。
            // 这里每帧从实时 Amount 读取并刷新文本/可见性，保证数值始终正确。
            int temp = Creature.GetPowerAmount<QianqiuBloomPower>();
            Label? label = Bar.GetNodeOrNull<Label>("TempHpLabel");
            if (temp > 0)
            {
                if (label == null)
                {
                    label = new Label();
                    label.Name = "TempHpLabel";
                    Bar.AddChild(label);
                }
                label.Visible = true;
                label.Text = $"+{temp}";
                label.AddThemeColorOverride("font_color", _color);
                label.AddThemeColorOverride("font_outline_color", new Color("003322"));
                label.AddThemeConstantOverride("outline_size", 4);
                _hpLabelField ??= AccessTools.Field(typeof(NHealthBar), "_hpLabel");
                if (_hpLabelField?.GetValue(Bar) is MegaLabel hpLabel)
                {
                    label.GlobalPosition = hpLabel.GlobalPosition
                        + new Vector2(hpLabel.Size.X + 6f, hpLabel.Size.Y * 0.5f - label.Size.Y * 0.5f);
                }
            }
            else if (label != null)
            {
                label.Visible = false;
            }

            // 血条上的临时生命"青色条"段（每帧驱动宽度）。
            if (_clone == null || !GodotObject.IsInstanceValid(_clone))
            {
                _poisonField ??= AccessTools.Field(typeof(NHealthBar), "_poisonForeground");
                _getFgWidth ??= typeof(NHealthBar).GetMethod("GetFgWidth", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, null, new[] { typeof(int) }, null);
                if (_poisonField?.GetValue(Bar) is not Control poison)
                {
                    return;
                }
                _clone = (Control)poison.Duplicate();
                _clone.Name = "QianqiuTempHpBar";
                _clone.SelfModulate = _color;
                poison.GetParent().AddChild(_clone);
                _clone.Visible = false;
            }

            if (temp <= 0)
            {
                _clone.Visible = false;
                return;
            }
            float tempWidth = (float)(_getFgWidth?.Invoke(Bar, new object[] { temp }) ?? 0);
            var parent = (Control)_clone.GetParent();
            _clone.OffsetLeft = Math.Max(0f, parent.Size.X - tempWidth);
            _clone.OffsetRight = 0f;
            _clone.Visible = true;
        }
        catch
        {
            // 血条尚未就绪时静默跳过
        }
    }
}

/// <summary>
/// 绽放：把临时生命段宿主节点挂到每个血条上（最底层），并绑定生物。
/// 实际挂载逻辑在 <see cref="TempHpBarNode.EnsureAttached"/>，与 RefreshValues 共用。
/// </summary>
[HarmonyPatch(typeof(NHealthBar), "RefreshForeground")]
public static class BloomHpForegroundPatch
{
    public static void Postfix(NHealthBar __instance)
    {
        try
        {
            Creature? creature = (Creature?)AccessTools.Field(typeof(NHealthBar), "_creature").GetValue(__instance);
            if (creature == null)
            {
                return;
            }
            TempHpBarNode.EnsureAttached(__instance, creature);
        }
        catch
        {
            // 血条尚未就绪时静默跳过。
        }
    }
}

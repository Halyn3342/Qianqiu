#nullable enable
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>
/// 绽放（临时生命）：Amount = 临时生命值。
/// 生命值要减少时优先扣除临时生命（ModifyHpLost 吸收），状态栏显示剩余临时生命（血量），数字颜色 #b7dec2。
/// 临时生命耗尽（Amount ≤ 0）后自动移除（状态栏与血条显示消失）。
/// <para>
/// 防御：RandomForeseer 等预测 mod 对"未注册 mirror 的钩子"会回退到真实调用钩子来预测
/// （如模拟"结束回合后呼唤打 6 点"），导致本方法的 SetAmount 在预测时把真实 Amount 扣掉
/// （表现为：呼唤在手牌时，绽放 +N 被反复扣减）。这里检测调用栈中是否包含预测模拟器，
/// 是则只计算吸收结果、不修改真实 Amount。
/// </para>
/// </summary>
public sealed class QianqiuBloomPower : QianqiuPower
{
    private static readonly Color _tempHpColor = new Color("3ec5ce");

    private bool _shouldRemove;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // 状态栏数字颜色
    public override Color AmountLabelColor => _tempHpColor;

    /// <summary>
    /// 当前是否处于"预测/模拟"上下文（RandomForeseer 等预测 mod 的模拟）。
    /// 预测会真实调用钩子来计算结果，但不应污染真实状态。
    /// </summary>
    private static bool IsPredictionSimulation()
    {
        try
        {
            StackTrace trace = new StackTrace(fNeedFileInfo: false);
            StackFrame[] frames = trace.GetFrames();
            if (frames == null)
            {
                return false;
            }
            foreach (StackFrame frame in frames)
            {
                string? typeName = frame.GetMethod()?.DeclaringType?.FullName;
                if (typeName != null &&
                    (typeName.Contains("RandomForeseer")
                     || typeName.Contains("CombatPrediction")
                     || typeName.Contains("PredictionSimulator")
                     || typeName.Contains("ModifyHpLostMirror")))
                {
                    return true;
                }
            }
        }
        catch
        {
            // 栈读取失败时按真实结算处理。
        }
        return false;
    }

    // 游戏 2026-12-10 更新给这个钩子加了 timing：真实结算（CreatureCmd.Damage）传 None，
    // 伤害预览传 Immediate / Poison。预览时只返回吸收结果，不扣真实层数。
    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != Owner || amount <= 0m)
        {
            return amount;
        }
        decimal absorbed = Math.Min(Amount, amount);
        if (absorbed > 0m)
        {
            // 预测/模拟（如 RandomForeseer 的结束回合血条预测）时只返回吸收结果，
            // 不改真实 Amount——否则呼唤在手牌时绽放会被反复扣减。
            if (timing == DamagePreviewTiming.None && !IsPredictionSimulation())
            {
                Flash();
                SetAmount((int)(Amount - absorbed), silent: false);
                if (Amount <= 0m)
                {
                    _shouldRemove = true;
                }
            }
        }
        return amount - absorbed;
    }

    public override async Task AfterModifyingHpLostAfterOsty()
    {
        if (_shouldRemove)
        {
            _shouldRemove = false;
            await PowerCmd.Remove(this);
        }
    }
}

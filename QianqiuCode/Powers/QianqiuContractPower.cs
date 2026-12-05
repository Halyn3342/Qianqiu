#nullable enable
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using System.Threading.Tasks;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>
/// 契约（挂在敌人身上）：该敌人每损失 Amount 点生命值（HP 实际减少），打出契约的玩家恢复 1 点生命。
/// Amount = 卡传入的阈值（未升级 10，升级 7）。
/// 多人模式：同一敌人身上可挂多个契约实例（Instanced），每张契约独立累计、各自结算，
/// 治疗只作用于打出契约的玩家（Applier）。
/// 注意：不能用 InstancedPerApplier——同一玩家重复对同一敌人打出契约会触发 PowerCmd 合并分支，
/// 把阈值 Amount 相加（7+7=14），变成"每扣 14 回 1"，吞掉重复契约的收益。
/// </summary>
public sealed class QianqiuContractPower : QianqiuPower
{
    private class Data
    {
        public decimal accumulated;
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // 每次打出都是独立实例（即使同一施加者）：多张契约各自累计、各自按各自阈值结算
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override object InitInternalData() => new Data();

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner || delta >= 0m)
        {
            return;
        }
        Data data = GetInternalData<Data>();
        data.accumulated += -delta;
        int healCount = (int)(data.accumulated / Amount);
        if (healCount > 0)
        {
            data.accumulated -= healCount * Amount;
            Flash();
            // 只治疗打出契约的玩家
            if (Applier?.Player?.Creature != null)
            {
                await CreatureCmd.Heal(Applier.Player.Creature, healCount);
            }
        }
    }
}

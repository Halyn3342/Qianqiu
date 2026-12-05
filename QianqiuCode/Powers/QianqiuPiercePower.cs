#nullable enable
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>
/// 看穿（debuff）：对该目标造成的伤害提升等同其层数的数值（每层 +1）。
/// 双向生效：玩家对拥有看穿的敌人、敌人对拥有看穿的玩家。
/// 该目标实际受到生命值伤害（未格挡部分 &gt; 0）后，层数减少三分之一（向上取整）。
/// 若伤害来源拥有顿悟（QianqiuPierceAmplifyPower），按减少的层数 × 顿悟层数获得格挡。
/// hover 描述通过 DamageBoost 变量直接显示具体提升数值。
/// </summary>
public sealed class QianqiuPiercePower : QianqiuPower
{
    private const string BoostKey = "DamageBoost";

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(BoostKey, 0m)];

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (Owner != target)
        {
            return 0m;
        }
        // 每层 +100%：层数直接作为增伤数值（2 层 → +2，5 层 → +5）
        return Amount;
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
        {
            DynamicVars[BoostKey].BaseValue = Amount;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        // 受到生命值伤害（未格挡部分 > 0）时层数减少三分之一（向上取整）：如 9→6、8→5、2→1、1→0；纯被格挡不触发
        if (target == Owner && result.UnblockedDamage > 0m)
        {
            Flash();
            int reduce = (Amount + 2) / 3; // ceil(Amount/3) 的整数写法
            int newAmount = Amount - reduce;
            if (newAmount != Amount)
            {
                await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, newAmount - Amount, null, null);
                // 顿悟：看穿被消耗时，攻击者获得等量格挡
                decimal epiphany = dealer?.GetPowerAmount<QianqiuPierceAmplifyPower>() ?? 0m;
                if (epiphany > 0 && dealer != null && dealer.IsAlive)
                {
                    await CreatureCmd.GainBlock(dealer, reduce * epiphany, ValueProp.Unpowered, null, false);
                }
            }
        }
    }
}

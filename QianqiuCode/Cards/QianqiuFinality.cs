#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 终焉：稀有 攻击牌，2 能量。失去 3 点生命，造成 8 点 + 目标最大生命值 8% 的伤害（升级后 10 点 + 12%）。
/// </summary>
public class QianqiuFinality() : QianqiuCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(8m),
        new ExtraDamageVar(1m),
        new DynamicVar("SelfLoss", 3m),
        // 额外伤害 = 目标最大生命值的 8%（升级后 12%），向下取整
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel card, Creature? target) =>
            {
                decimal pct = card.IsUpgraded ? 0.12m : 0.08m;
                return target?.MaxHp is int maxHp ? Math.Floor(maxHp * pct) : 0;
            })
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        // 先失去 3 点生命（无视格挡）
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars["SelfLoss"].BaseValue,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        // 再造成 基础 + 目标最大生命值百分比 的伤害（数值来自 CalculatedDamageVar，与卡面预览一致）
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m); // 8 → 10（百分比 8% → 12% 由 multiplier 中的 IsUpgraded 处理）
    }
}

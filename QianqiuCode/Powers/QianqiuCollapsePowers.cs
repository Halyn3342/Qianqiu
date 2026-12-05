#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>
/// 崩坏（debuff）：目标回合开始时，失去 最大生命 × 层数% 点最大生命，且不低于层数点。
/// 目标回合结束时减少 1 层（到 0 自动移除）。
/// </summary>
public sealed class QianqiuCollapsePower : QianqiuPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner) && side == Owner.Side)
        {
            // 扣除目标的生命上限（LoseMaxHp），而非造成伤害
            int maxHpLoss = (int)Math.Max(Amount / 100m * Owner.MaxHp, Amount);
            // v0.114.0：第 4 个参数由 bool 改为来源卡牌（CardModel?）
            await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), Owner, maxHpLoss, null);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        // 目标（持有崩坏者）自己的回合结束时减少 1 层；到 0 自动移除。
        if (side == Owner.Side && participants.Contains(Owner) && Amount > 0)
        {
            await PowerCmd.Decrement(this);
        }
    }
}

/// <summary>
/// 崩坏触发（挂在玩家）：你的每次攻击（一张攻击牌算一次，多段只算一次）对敌人造成生命伤害时，使其获得 1 层崩坏。
/// <para>
/// 注意：AfterAttack 是战斗全局钩子（队友/敌人的攻击也会触发），必须用
/// <c>command.Attacker == Owner</c> 限定只有自己发起的攻击才叠崩坏，
/// 否则"任意一方打出崩坏后，所有人攻击都会给对方叠崩坏"。
/// </para>
/// </summary>
public sealed class QianqiuCollapseAmplifyPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        // 只对自己（挂载者）发起的攻击生效；队友/敌人发起的攻击不受影响。
        if (command.Attacker != Owner)
        {
            return;
        }
        // 每个受到生命伤害的敌人只叠 1 层（多段攻击不再每段都叠）
        var receivers = new HashSet<Creature>();
        foreach (List<DamageResult> hitList in command.Results)
        {
            foreach (DamageResult r in hitList)
            {
                if (r.UnblockedDamage > 0 && r.Receiver != null && r.Receiver != Owner)
                {
                    receivers.Add(r.Receiver);
                }
            }
        }
        foreach (Creature receiver in receivers)
        {
            await PowerCmd.Apply<QianqiuCollapsePower>(choiceContext, receiver, 1, Owner, command.ModelSource as MegaCrit.Sts2.Core.Models.CardModel);
        }
    }
}

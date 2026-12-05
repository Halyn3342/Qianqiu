#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Api;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>
/// 已知结局（能力）：每当你通过预知丢弃 1 张牌，给予随机敌人 Amount 层看穿。
/// 本能力只作标记，触发逻辑在 <see cref="QianqiuForesight.Foresee"/> 中（那里知道丢了几张）。
/// </summary>
public sealed class QianqiuKnownEndingPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

/// <summary>
/// 法力潮汐（能力）：你的回合结束时，若法力已满，获得 法力上限 × Amount 的格挡。
/// 回合结束时获得的格挡会保留到敌人回合，在你的下个回合开始时才清除。
/// </summary>
public sealed class QianqiuManaTidePower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || Owner.Player == null || !Owner.IsAlive)
        {
            return;
        }
        if (QianqiuCombatQueries.IsManaFull(Owner.Player))
        {
            Flash();
            decimal block = Mana.GetMaxFor(Owner.Player) * Amount;
            await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null, false);
        }
    }
}

/// <summary>
/// 泥淖之躯（能力）：每当你的一张黑爪牌被消耗，获得 Amount 点格挡。写法同原版"无惧疼痛"(FeelNoPain)。
/// </summary>
public sealed class QianqiuMireBodyPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool _)
    {
        if (card.Owner?.Creature == Owner && QianqiuShadow.IsShadowTouched(card, Owner))
        {
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
        }
    }
}

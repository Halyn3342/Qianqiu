#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>定义（能力）：你每回合打出的前 N(Amount) 张牌获得黑爪附魔。</summary>
public sealed class QianqiuDefinitionPower : QianqiuPower
{
    private int _cardsPlayedThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        _cardsPlayedThisTurn = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsAutoPlay || cardPlay.Card.Owner?.Creature != Owner)
        {
            return;
        }
        if (_cardsPlayedThisTurn < (int)Amount)
        {
            QianqiuShadow.Enchant(cardPlay.Card, choiceContext);
            _cardsPlayedThisTurn++;
        }
    }
}

/// <summary>脉动（能力）：每回合结束时恢复自身最大生命值 Amount%（卡打出时施加 5，升级施加 8）。</summary>
public sealed class QianqiuPulsePower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side)
        {
            return;
        }
        int heal = (int)Math.Floor(Owner.MaxHp * Amount / 100m);
        await CreatureCmd.Heal(Owner, heal, false);
    }
}

/// <summary>精通（能力）：每当你将一张牌变为或附魔黑爪时，抽 1 张牌并获得 1 点法力。</summary>
public sealed class QianqiuMasteryPower : QianqiuPower
{
    private bool _subscribed;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (!_subscribed)
        {
            QianqiuShadow.Enchanted += OnShadowEnchanted;
            _subscribed = true;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 黑化形态下，每打出一张（非静态黑爪的）攻击牌即视为"黑爪附魔"。
        if (cardPlay.Card.Owner?.Creature == Owner
            && cardPlay.Card is not IShadowTouched
            && cardPlay.Card.Type == CardType.Attack
            && Owner.HasPower<QianqiuBlackFormPower>())
        {
            await Trigger(choiceContext);
        }
    }

    private async void OnShadowEnchanted(CardModel card, PlayerChoiceContext context)
    {
        if (card.Owner?.Creature != Owner)
        {
            return;
        }
        await Trigger(context);
    }

    private async Task Trigger(PlayerChoiceContext context)
    {
        await CardPileCmd.Draw(context, 1, Owner.Player);
        await PlayerCmd.GainStars(1, Owner.Player);
    }
}

/// <summary>连招（能力）：每回合你打出的第 1 张黑爪牌打出后，加入 Amount 张 0 费随机黑爪牌到手牌（多人模式下只限自己打出的黑爪牌触发）。</summary>
public sealed class QianqiuComboPower : QianqiuPower
{
    private bool _triggeredThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        // 只在自己回合开始时重置，避免多人模式下被其他玩家的回合干扰。
        if (player == Owner.Player)
        {
            _triggeredThisTurn = false;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 只在自己打出的黑爪牌触发（多人模式下其他玩家打出黑爪牌不会误触发自己抽牌）。
        // "每回合第 1 张"以自己回合为准。
        if (_triggeredThisTurn || cardPlay.IsAutoPlay
            || cardPlay.Card.Owner?.Creature != Owner
            || !QianqiuShadow.IsShadowTouched(cardPlay.Card, Owner))
        {
            return;
        }
        _triggeredThisTurn = true;

        CardModel[] tokens = [ModelDb.Card<QianqiuStab>(), ModelDb.Card<QianqiuShield>(), ModelDb.Card<QianqiuLance>(), ModelDb.Card<QianqiuCrossbow>(), ModelDb.Card<QianqiuAxe>(), ModelDb.Card<QianqiuMusket>()];
        for (int i = 0; i < (int)Amount; i++)
        {
            CardModel model = Owner.Player.PlayerRng.Transformations.NextItem(tokens);
            // 用战斗卡池创建（带 CardScope），否则手牌无法识别、卡在空中
            CardModel card = Owner.CombatState.CreateCard(model, Owner.Player);
            card.EnergyCost.SetThisCombat(0); // 能量 0，法力需求保持
            card.AddKeyword(CardKeyword.Exhaust); // 带消耗
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner.Player);
        }
    }
}

/// <summary>坚韧体魄（能力）：每回合开始时获得自身最大生命值 Amount% 的格挡。</summary>
public sealed class QianqiuToughBodyPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side)
        {
            return;
        }
        int block = (int)Math.Floor(Owner.MaxHp * Amount / 100m);
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Move, null, false);
    }
}

/// <summary>攻略书（能力）：每回合开始时对所有敌人施加 Amount 层看穿。</summary>
public sealed class QianqiuStrategyGuidePower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side)
        {
            return;
        }
        await PowerCmd.Apply<QianqiuPiercePower>(new ThrowingPlayerChoiceContext(), combatState.HittableEnemies, Amount, Owner, null);
    }
}

/// <summary>洞悉弱点（能力）：每回合第 1 张攻击牌对拥有看穿的敌人额外造成 Amount% 伤害（卡牌施加 50，升级 100）。
/// 乘法乘区（ModifyDamageMultiplicative 返回 1 + Amount/100），作用于虚弱/易伤等加算加成之后。</summary>
public sealed class QianqiuInsightWeaknessPower : QianqiuPower
{
    private int _attacksThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        _attacksThisTurn = 0;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer == Owner && _attacksThisTurn == 0 && cardSource?.Type == CardType.Attack
            && target != null && target.HasPower<QianqiuPiercePower>())
        {
            return 1m + Amount / 100m;
        }
        return 1m;
    }

    public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        // 只统计自己发起的攻击（多人模式下队友的攻击不应占用"每回合第一张"）
        if (command.Attacker != Owner)
        {
            return Task.CompletedTask;
        }
        _attacksThisTurn++;
        return Task.CompletedTask;
    }
}

/// <summary>黑化形态（能力标识）：有它时你的所有攻击牌视为黑爪附魔。</summary>
public sealed class QianqiuBlackFormPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>
    /// 黑化形态下：所有攻击牌（黑爪附魔）动态获得"消耗"关键字（全局来源，随本能力存在而生效）。
    /// 与静态黑爪牌 / Enchant 附魔路径的 Exhaust 保持一致的机制（消耗 + 法力代付）。
    /// </summary>
    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords)
    {
        if (card.Type == CardType.Attack
            && card.Owner?.Creature == Owner
            && card.Pile?.Type is PileType.Hand or PileType.Play)
        {
            keywords.Add(CardKeyword.Exhaust);
            return true;
        }
        return false;
    }
}

/// <summary>黑化形态提供的法力上限加成（Amount = 加成值）。</summary>
public sealed class QianqiuMaxManaPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

/// <summary>反击姿态（临时荆棘标记）：卡牌打出时已施加等量荆棘（ThornsPower），本能力只负责在下次我方回合开始时移除等量荆棘层数（即"本回合的临时荆棘"）。</summary>
public sealed class QianqiuCounterStancePower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        // 移除 Amount 层荆棘（临时荆棘到期）
        await PowerCmd.Apply<ThornsPower>(choiceContext, Owner, -Amount, Owner, null);
        await PowerCmd.Remove(this);
    }
}

/// <summary>瞬步：你打出的下一张牌费用 -1（本回合内），未使用时回合结束移除。</summary>
public sealed class QianqiuNextCardCostDownPower : QianqiuPower
{
    private CardModel? _source;
    private bool _used;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        _source = cardSource;
        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!CombatManager.Instance.IsInProgress || card.Owner?.Creature != Owner)
        {
            return false;
        }
        if (card == _source || _used)
        {
            return false; // 不作用于瞬步本身，也只用一次
        }
        if (card.Pile?.Type is not (PileType.Hand or PileType.Play))
        {
            return false;
        }
        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != _source && cardPlay.Card.Owner?.Creature == Owner)
        {
            _used = true;
            await PowerCmd.Remove(this); // 用掉后移除
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side)
        {
            await PowerCmd.Remove(this);
        }
    }
}

/// <summary>赋能：本回合你的黑爪牌每段攻击伤害 +Amount；你的回合结束时移除。</summary>
public sealed class QianqiuEmpowerPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (base.Owner != dealer || !props.IsPoweredAttack() || cardSource == null)
        {
            return 0m;
        }
        return QianqiuShadow.IsShadowTouched(cardSource, base.Owner) ? base.Amount : 0m;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side)
        {
            await PowerCmd.Remove(this);
        }
    }
}

/// <summary>庇护：本回合结束时恢复已损失生命值 Amount%（如 20% 已损失生命值）的生命值。</summary>
public sealed class QianqiuShelterPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side)
        {
            // 本回合结束时，恢复"已损失生命值 × Amount%"（如 20% 已损失生命值）
            int lostHp = Owner.MaxHp - Owner.CurrentHp;
            int heal = (int)Math.Floor(lostHp * Amount / 100m);
            if (heal > 0)
            {
                await CreatureCmd.Heal(Owner, heal, false);
            }
            await PowerCmd.Remove(this);
        }
    }
}

/// <summary>回响：本回合内每打出 2 张牌获得 Amount 点生命值上限。</summary>
public sealed class QianqiuEchoPower : QianqiuPower
{
    private int _cardsPlayed;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner)
        {
            return;
        }
        _cardsPlayed++;
        while (_cardsPlayed >= 2)
        {
            _cardsPlayed -= 2;
            await CreatureCmd.GainMaxHp(Owner, Amount);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side)
        {
            await PowerCmd.Remove(this);
        }
    }
}

/// <summary>
/// 顿悟：每当你的攻击使敌人的看穿因受伤而减少时，你获得（减少的层数 × Amount）点格挡。
/// 本能力只作标记，格挡在 QianqiuPiercePower.AfterDamageReceived 中发放（那里知道减少了多少层）。
/// 设计意图：把看穿的消耗转化为防御，而不是再放大伤害。
/// </summary>
public sealed class QianqiuPierceAmplifyPower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

/// <summary>
/// 同化（本场战斗）：绑定敌人每次获得格挡时记账；你的回合开始时（格挡清除之后）一次性发放等量格挡。
/// 采用"回合开始后发放"而非"格挡不清"类机制：新格挡遵循正常生命周期，不会触发 Blur/壁垒式的 ShouldClearBlock。
/// </summary>
public sealed class QianqiuAssimilationPower : QianqiuPower
{
    public Creature? BoundEnemy { get; set; }

    private decimal _deferred; // 记账，待你的回合开始时发放

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature == BoundEnemy && amount > 0)
        {
            _deferred += amount; // 记账：你的回合开始时统一发放等量格挡
        }
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // 你的回合开始（格挡清除已完成）：发放记账的等量格挡
        if (side == Owner.Side && participants.Contains(Owner) && _deferred > 0)
        {
            decimal amount = _deferred;
            _deferred = 0;
            await CreatureCmd.GainBlock(Owner, amount, ValueProp.Move, null, false);
        }
    }
}

/// <summary>
/// 深度观察（下回合临时敏捷）：下回合开始时获得 Amount 点敏捷，并在该回合结束时回滚移除。
/// </summary>
public sealed class QianqiuNextTurnDexterityUpPower : QianqiuPower
{
    private bool _applied;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side || _applied)
        {
            return;
        }
        // 下回合开始：给予真实敏捷（与 QianqiuReadStrengthUpPower 同款做法），回合结束时回滚
        _applied = true;
        await PowerCmd.Apply<DexterityPower>(new ThrowingPlayerChoiceContext(), Owner, Amount, Owner, null, silent: true);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        // 本回合已生效（_applied）后再合并层数（回合内又打出深度观察）时，
        // 按增量立即补上敏捷，否则回合结束回滚会按合并后的全量扣，导致敏捷被多扣。
        if (power == this && _applied && amount != Amount)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, amount, Owner, null, silent: true);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side && _applied)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, -Amount, Owner, null, silent: true);
            await PowerCmd.Remove(this);
        }
    }
}

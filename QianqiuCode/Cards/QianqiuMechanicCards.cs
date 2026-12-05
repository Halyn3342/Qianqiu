#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Api;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

// ============================================================================
// 2026-12 新机制卡牌（10 张）
// 预知（天书）：翻阅、剧透、已知结局、天命攻略
// 满溢（法力取舍）：盈月、静水、法力潮汐
// 识破意图：料敌先机（另有改版的敏感打击、原有的感知）
// 黑爪消耗回报：泥淖之躯、泥淖之爪
// ============================================================================

// ---------------------------------------------------------------- 预知 ----

/// <summary>翻阅（普通技能）：1 费。获得 7 点格挡。预知 3（升级 10 格挡、预知 4）。</summary>
public class QianqiuLeafThrough() : QianqiuCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(7, ValueProp.Move),
        new DynamicVar("Foresight", 3m)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [QianqiuHoverTips.Foresight];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await QianqiuForesight.Foresee(choiceContext, Owner, DynamicVars["Foresight"].IntValue);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);        // 7 → 10
        DynamicVars["Foresight"].UpgradeValueBy(1m); // 3 → 4
    }
}

/// <summary>剧透（罕见技能）：0 能量 + 1 法力。预知 5，抽 1 张牌（升级抽 2 张）。</summary>
public class QianqiuSpoiler() : QianqiuCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override int CanonicalStarCost => 1;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Foresight", 5m),
        new CardsVar(1)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [QianqiuHoverTips.Foresight];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先预知再抽：把不想要的牌丢掉，再抽到想要的
        await QianqiuForesight.Foresee(choiceContext, Owner, DynamicVars["Foresight"].IntValue);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m); // 1 → 2
}

/// <summary>已知结局（罕见能力）：1 费。每当你通过预知丢弃 1 张牌，给予随机敌人 2 层看穿（升级 3 层）。</summary>
public class QianqiuKnownEnding() : QianqiuCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Pierce", 2m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        QianqiuHoverTips.Foresight,
        HoverTipFactory.FromPower<QianqiuPiercePower>()
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuKnownEndingPower>(choiceContext, Owner.Creature, DynamicVars["Pierce"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Pierce"].UpgradeValueBy(1m); // 2 → 3
}

/// <summary>
/// 天命攻略（稀有攻击）：2 费。预知 3。造成 8 点伤害；本回合你每通过预知丢弃过 1 张牌，额外造成 1 次（升级 10 点）。
/// 先预知再结算，所以本牌自己的预知也计入次数。
/// </summary>
public class QianqiuFateGuide() : QianqiuCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new DynamicVar("Foresight", 3m)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [QianqiuHoverTips.Foresight];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await QianqiuForesight.Foresee(choiceContext, Owner, DynamicVars["Foresight"].IntValue);
        int hits = 1 + QianqiuForesight.DiscardedThisTurn(Owner);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(hits)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m); // 8 → 10
}

// ---------------------------------------------------------------- 满溢 ----

/// <summary>盈月（普通攻击）：1 费。造成 9 点伤害。满溢：改为对所有敌人造成（升级 12 点）。</summary>
public class QianqiuFullMoon() : QianqiuCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [QianqiuHoverTips.Overflow];
    protected override bool ShouldGlowGoldInternal => QianqiuCombatQueries.IsManaFull(Owner);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        // 本牌不消耗法力，所以打出时的法力就是"满溢"判定时的法力
        if (QianqiuCombatQueries.IsManaFull(Owner))
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
                .TargetingAllOpponents(CombatState!).Execute(choiceContext);
        }
        else
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target).Execute(choiceContext);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m); // 9 → 12
}

/// <summary>静水（罕见技能）：1 费。获得 8 点格挡。满溢：再获得一次（升级 11 点）。</summary>
public class QianqiuStillWater() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [QianqiuHoverTips.Overflow];
    protected override bool ShouldGlowGoldInternal => QianqiuCombatQueries.IsManaFull(Owner);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool overflow = QianqiuCombatQueries.IsManaFull(Owner);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        if (overflow)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m); // 8 → 11
}

/// <summary>法力潮汐（稀有能力）：2 费。你的回合结束时，若法力已满，获得等于法力上限 ×2 的格挡（升级后 1 费）。</summary>
public class QianqiuManaTide() : QianqiuCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Multiplier", 2m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        QianqiuHoverTips.Overflow,
        HoverTipFactory.FromPower<QianqiuManaTidePower>()
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuManaTidePower>(choiceContext, Owner.Creature, DynamicVars["Multiplier"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1); // 2 费 → 1 费
}

// ------------------------------------------------------------ 识破意图 ----

/// <summary>料敌先机（罕见攻击）：1 费。造成 8 点伤害。识破意图：若目标意图为攻击，抽 1 张牌并获得 1 点法力（升级 11 点）。</summary>
public class QianqiuForestall() : QianqiuCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new CardsVar(1),
        new StarsVar(1)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [QianqiuHoverTips.ReadIntent];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        // 在攻击前读取意图（目标被打死后就读不到了）
        bool intendsToAttack = cardPlay.Target.Monster?.IntendsToAttack == true;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);
        if (intendsToAttack)
        {
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
            await PlayerCmd.GainStars(DynamicVars.Stars.BaseValue, Owner);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m); // 8 → 11
}

// -------------------------------------------------------- 黑爪消耗回报 ----

/// <summary>泥淖之躯（罕见能力）：1 费。每当你的一张黑爪牌被消耗，获得 3 点格挡（升级 4 点）。</summary>
public class QianqiuMireBody() : QianqiuCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BlockPerExhaust", 3m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuMireBodyPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuMireBodyPower>(choiceContext, Owner.Creature, DynamicVars["BlockPerExhaust"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["BlockPerExhaust"].UpgradeValueBy(1m); // 3 → 4
}

/// <summary>
/// 泥淖之爪（稀有攻击）：1 费。造成 6 点伤害；你的消耗牌堆中每有 1 张黑爪牌，伤害 +2（升级 +3）。
/// 写法同原版"灰烬打击"(AshenStrike)。
/// </summary>
public class QianqiuMireClaw() : QianqiuCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(6m),
        new ExtraDamageVar(2m),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel card, Creature? _) => QianqiuCombatQueries.ShadowCardsInExhaustPile(card.Owner))
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).Execute(choiceContext);
    }
    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(1m); // +2 → +3
}

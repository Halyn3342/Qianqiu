#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>护佑护符（普通技能）：1 费。获得 8 点格挡；若你本回合失去过生命，回复 3 点生命（升级 11 格挡）。</summary>
public class QianqiuAmulet() : QianqiuCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8, ValueProp.Move),
        new HealVar(3m)
    ];
    // 条件满足时卡牌发金光（同原版"怨恨"）
    protected override bool ShouldGlowGoldInternal => MoeNegiMod.Qianqiu.Api.QianqiuCombatQueries.LostHpThisTurn(Owner.Creature);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        if (MoeNegiMod.Qianqiu.Api.QianqiuCombatQueries.LostHpThisTurn(Owner.Creature))
        {
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue, false);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m); // 8 → 11
}

/// <summary>献祭（罕见技能）：0 费。失去 3 点生命，获得 3 点法力，抽 2 张牌（升级失去 2 点生命）。</summary>
public class QianqiuSacrifice() : QianqiuCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new StarsVar(3),
        new CardsVar(2),
        new DynamicVar("Loss", 3m)
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars["Loss"].BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        await PlayerCmd.GainStars(DynamicVars.Stars.BaseValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade() => DynamicVars["Loss"].UpgradeValueBy(-1m); // 3 → 2
}

/// <summary>庇护（罕见技能）：1 费，消耗。本回合结束时恢复已损失生命值 30%（升级 40%）的生命值。</summary>
public class QianqiuShelter() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Power", 30m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuShelterPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuShelterPower>(choiceContext, Owner.Creature, DynamicVars["Power"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Power"].UpgradeValueBy(10m); // 30 → 40
}

/// <summary>回响（罕见技能）：1 能量 + 1 法力。本回合内每打出 2 张牌获得 1 点生命值上限（升级 2 点）。</summary>
public class QianqiuEcho() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override int CanonicalStarCost => 1;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Power", 1m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuEchoPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuEchoPower>(choiceContext, Owner.Creature, DynamicVars["Power"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Power"].UpgradeValueBy(1m);
}

/// <summary>共鸣（稀有技能）：0 能量 + 3 法力，消耗。选择 2 张弃牌堆中的牌消耗，获得 2 点力量与 2 点敏捷（升级获得保留）。</summary>
public class QianqiuResonanceRitual() : QianqiuCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override int CanonicalStarCost => 3;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var selected = (await CardSelectCmd.FromCombatPile(
            choiceContext, Owner.PlayerCombatState.DiscardPile, Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, 2), _ => true)).ToList();
        foreach (CardModel c in selected)
        {
            await CardCmd.Exhaust(choiceContext, c);
        }
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
    }
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}

/// <summary>暴雨（稀有技能）：1 能量 + 3 法力。丢弃所有手牌，用随机的黑爪牌塞满你的手牌（获得的牌依然带消耗；升级后 1 能量 + 2 法力）。</summary>
public class QianqiuDarkStorm() : QianqiuCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override int CanonicalStarCost => 3;
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 丢弃所有手牌
        var hand = Owner.PlayerCombatState.Hand.Cards.ToList();
        if (hand.Count > 0)
        {
            await CardCmd.Discard(choiceContext, hand);
        }
        // 用随机的黑爪牌塞满手牌（黑爪 canonical 自带消耗，保留）
        CardModel[] pool = [ModelDb.Card<QianqiuStab>(), ModelDb.Card<QianqiuShield>(), ModelDb.Card<QianqiuLance>(), ModelDb.Card<QianqiuCrossbow>(), ModelDb.Card<QianqiuAxe>(), ModelDb.Card<QianqiuMusket>()];
        while (Owner.PlayerCombatState.Hand.Cards.Count < CardPile.MaxCardsInHand)
        {
            CardModel model = Owner.PlayerRng.Transformations.NextItem(pool);
            CardModel card = CombatState!.CreateCard(model, Owner);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
    }
    protected override void OnUpgrade() => UpgradeStarCostBy(-1); // 3 法力 → 2 法力
}

/// <summary>协查任务（普通技能）：1 费。给予所有敌人 4 层看穿，抽 1 张牌（升级 5 层看穿，抽 2 张牌）。</summary>
public class QianqiuJointTask() : QianqiuCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<QianqiuPiercePower>("Pierce", 4m),
        new CardsVar(1)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuPiercePower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<QianqiuPiercePower>(choiceContext, CombatState?.HittableEnemies, DynamicVars["Pierce"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Pierce"].UpgradeValueBy(1m); // 4 → 5
        DynamicVars.Cards.UpgradeValueBy(1m); // 1 → 2
    }
}

/// <summary>认知屏障（罕见技能）：1 费。给予所有敌人 6 层看穿，每实际给予 1 层获得 1 点格挡（人工制品抵消的层数不计，升级 7 层）。</summary>
public class QianqiuCognitiveBarrier() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Pierce", 6m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuPiercePower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var enemies = CombatState?.HittableEnemies;
        int total = 0;
        if (enemies != null)
        {
            foreach (Creature e in enemies)
            {
                int before = (int)e.GetPowerAmount<QianqiuPiercePower>();
                await PowerCmd.Apply<QianqiuPiercePower>(choiceContext, e, DynamicVars["Pierce"].BaseValue, Owner.Creature, this);
                int after = (int)e.GetPowerAmount<QianqiuPiercePower>();
                total += Math.Max(0, after - before);
            }
        }
        await CreatureCmd.GainBlock(Owner.Creature, total, ValueProp.Move, cardPlay, false);
    }
    protected override void OnUpgrade() => DynamicVars["Pierce"].UpgradeValueBy(2m); // 6 → 8
}

/// <summary>顿悟（稀有能力卡）：2 费（升级后 1 费）。每当你的攻击使敌人的看穿减少时，你获得等量的格挡。</summary>
public class QianqiuEpiphany() : QianqiuCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuPierceAmplifyPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuPierceAmplifyPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1); // 2 费 → 1 费
}

/// <summary>通晓（罕见技能）：1 费，消耗。获得等量与所有敌人看穿层数总和的格挡（升级后移除消耗）。</summary>
public class QianqiuComprehension() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 只统计所有敌人看穿层数总和来获得格挡；不再消耗（移除）敌人的看穿层数。
        var enemies = CombatState?.HittableEnemies;
        int total = 0;
        if (enemies != null)
        {
            foreach (Creature e in enemies)
            {
                total += (int)e.GetPowerAmount<QianqiuPiercePower>();
            }
        }
        await CreatureCmd.GainBlock(Owner.Creature, total, ValueProp.Move, cardPlay, false);
    }
    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust); // 移除消耗
}

/// <summary>同化（稀有技能）：1 能量 + 1 法力，消耗。选择 1 名敌人，本场战斗对方获得格挡时你在下回合开始时获得等量格挡（升级后不消耗法力）。</summary>
public class QianqiuAssimilation() : QianqiuCard(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override int CanonicalStarCost => 1;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuAssimilationPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
        {
            return;
        }
        QianqiuAssimilationPower? power = await PowerCmd.Apply<QianqiuAssimilationPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        if (power != null)
        {
            power.BoundEnemy = cardPlay.Target;
        }
    }
    protected override void OnUpgrade() => UpgradeStarCostBy(-1); // 1 法力 → 0 法力
}

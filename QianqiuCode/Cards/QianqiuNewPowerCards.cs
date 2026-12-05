#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>月光（罕见能力）：2 费，虚无。获得 2 点最大生命值（升级后 5 点，虚无保留）。</summary>
public class QianqiuResonance() : QianqiuCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("MaxHpGain", 2m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await CreatureCmd.GainMaxHp(Owner.Creature, (int)DynamicVars["MaxHpGain"].BaseValue);
    protected override void OnUpgrade()
    {
        DynamicVars["MaxHpGain"].UpgradeValueBy(3m); // 2 → 5（虚无词条保留）
    }
}

/// <summary>定义（稀有能力）：1 费。你每回合打出的前 1 张牌获得黑爪附魔（升级后前 2 张）。</summary>
public class QianqiuDefinition() : QianqiuCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuDefinitionPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Count", 1m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuDefinitionPower>(choiceContext, Owner.Creature, DynamicVars["Count"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Count"].UpgradeValueBy(1m);
}

/// <summary>脉动（罕见能力）：2 费。每回合结束时恢复自身最大生命值 5%（升级后恢复 8%，费用不变）。</summary>
public class QianqiuPulse() : QianqiuCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuPulsePower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuPulsePower>(choiceContext, Owner.Creature, IsUpgraded ? 8 : 5, Owner.Creature, this);
    protected override void OnUpgrade()
    {
        // 升级：恢复比例 5% → 8%（由 OnPlay 中的 IsUpgraded 分支处理），费用不再降低。
    }
}

/// <summary>感知（罕见技能）：1 费。获得 10 点格挡；目标敌人的意图若包含攻击，给予其 3 层虚弱，否则给予 3 层易伤（升级后 0 费）。</summary>
public class QianqiuPerception() : QianqiuCard(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(10, ValueProp.Move),
        new PowerVar<WeakPower>("Weak", 3m),
        new PowerVar<VulnerablePower>("Vuln", 3m)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (cardPlay.Target.Monster?.IntendsToAttack == true)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        }
        else
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars["Vuln"].BaseValue, Owner.Creature, this);
        }
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1); // 1 费 → 0 费
}

/// <summary>精通（稀有能力）：2 费。每当你将一张牌变为或附魔黑爪时，抽 1 张牌并获得 1 点法力（升级后 1 费）。</summary>
public class QianqiuMastery() : QianqiuCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StarsVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuMasteryPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuMasteryPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>连招（罕见能力）：1 费。每回合第 1 张黑爪牌打出后，加入 1 张 0 费随机黑爪牌到手牌（升级后 2 张）。</summary>
public class QianqiuCombo() : QianqiuCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuComboPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Count", 1m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuComboPower>(choiceContext, Owner.Creature, DynamicVars["Count"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Count"].UpgradeValueBy(1m);
}

/// <summary>玉竹笛（稀有能力）：3 费，虚无。所有玩家获得 5 层再生（升级后 2 费）。</summary>
public class QianqiuJadeFlute() : QianqiuCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RegenPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 多人模式：对所有玩家（含队友）的 Creature 施加 7 层再生。
        // 参考原版 OneForAll 的"所有玩家获得X"实现：遍历 CombatState.Players，
        // 逐个对 player.Creature 施加 RegenPower。
        foreach (Player player in CombatState?.Players ?? Array.Empty<Player>())
        {
            await PowerCmd.Apply<RegenPower>(choiceContext, player.Creature, 7, Owner.Creature, this);
        }
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>强化药剂（罕见能力）：1 费。获得 1 点力量、1 点敏捷（升级后 2/2）。</summary>
public class QianqiuFortifyPotion() : QianqiuCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<StrengthPower>("Strength", 1m),
        new PowerVar<DexterityPower>("Dexterity", 1m)
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, DynamicVars["Strength"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, DynamicVars["Dexterity"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
        DynamicVars["Dexterity"].UpgradeValueBy(1m);
    }
}

/// <summary>坚韧体魄（稀有能力）：2 费。每回合开始时获得自身最大生命值 10% 的格挡（升级后 15%）。</summary>
public class QianqiuToughBody() : QianqiuCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuToughBodyPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Percent", 10m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuToughBodyPower>(choiceContext, Owner.Creature, DynamicVars["Percent"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Percent"].UpgradeValueBy(5m);
}

/// <summary>攻略书（稀有能力）：1 费。每回合开始时对所有敌人施加 2 层看穿（升级后 3 层）。</summary>
public class QianqiuStrategyGuide() : QianqiuCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuStrategyGuidePower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Pierce", 2m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuStrategyGuidePower>(choiceContext, Owner.Creature, DynamicVars["Pierce"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Pierce"].UpgradeValueBy(1m); // 2 → 3
}

/// <summary>洞悉弱点（稀有能力）：1 费。每回合第 1 张攻击牌对拥有看穿的敌人额外造成 50% 伤害（升级后 100%）。
/// 乘法乘区，作用于虚弱/易伤等加算加成之后（ModifyDamageMultiplicative）。</summary>
public class QianqiuInsightWeakness() : QianqiuCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuInsightWeaknessPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Power", 50m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuInsightWeaknessPower>(choiceContext, Owner.Creature, DynamicVars["Power"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["Power"].UpgradeValueBy(50m); // 50% → 100%
}

/// <summary>黑化形态（稀有能力）：3 费。获得 5 点力量、3 点法力上限，你的任何攻击牌都被附魔黑爪（升级后保留）。</summary>
public class QianqiuBlackForm() : QianqiuCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<QianqiuBlackFormPower>(),
        HoverTipFactory.FromPower<QianqiuMaxManaPower>(),
        HoverTipFactory.FromPower<StrengthPower>()
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<QianqiuBlackFormPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        await PowerCmd.Apply<QianqiuMaxManaPower>(choiceContext, Owner.Creature, 3, Owner.Creature, this);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 5, Owner.Creature, this);
    }
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}

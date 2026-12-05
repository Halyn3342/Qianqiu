#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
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

/// <summary>闪身（罕见技能）：0 费。你的下回合开始时获得 1 点能量（升级后 2 点）。</summary>
public class QianqiuSidestep() : QianqiuCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Energy.IntValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m); // 1 → 2
}

/// <summary>相位转换（普通技能）：0 能量 + 1 法力。获得 1 点能量（升级后 2 点）。</summary>
public class QianqiuPhaseShift() : QianqiuCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override int CanonicalStarCost => 1;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m); // 1 → 2
}

/// <summary>早有准备（稀有技能）：0 费，消耗。抽 1 张牌，获得 1 点能量与 1 点法力，
/// 从 3 张随机黑爪牌中选择 1 张加入手牌（升级后固有）。</summary>
public class QianqiuPrepared() : QianqiuCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // 3 选 1 的黑爪牌池：静态黑爪战斗牌（不含基础召唤类）。
    private static readonly CardModel[] ShadowPool =
    [
        ModelDb.Card<QianqiuStab>(),
        ModelDb.Card<QianqiuShield>(),
        ModelDb.Card<QianqiuLance>(),
        ModelDb.Card<QianqiuCrossbow>(),
        ModelDb.Card<QianqiuAxe>(),
        ModelDb.Card<QianqiuMusket>(),
        ModelDb.Card<QianqiuWhip>(),
        ModelDb.Card<QianqiuOneHand>(),
        ModelDb.Card<QianqiuGreatsword>(),
        ModelDb.Card<QianqiuBigShield>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new EnergyVar(1), new StarsVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await PlayerCmd.GainStars(DynamicVars.Stars.BaseValue, Owner);

        // 从黑爪池随机抽 3 张不同 canonical 牌
        var rng = Owner.PlayerRng.Transformations;
        var models = new List<CardModel>();
        int guard = 0;
        while (models.Count < 3 && models.Count < ShadowPool.Length && guard++ < 100)
        {
            CardModel? c = rng.NextItem(ShadowPool);
            if (c != null && !models.Contains(c))
            {
                models.Add(c);
            }
        }
        if (models.Count == 0)
        {
            return;
        }

        // canonical 无法在选择界面渲染，先实例化为战斗牌再展示选择
        List<CardModel> options = models.Select(c => CombatState!.CreateCard(c, Owner)).ToList();
        CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner, canSkip: true);
        if (chosen == null)
        {
            return;
        }
        QianqiuShadow.Enchant(chosen, choiceContext); // 黑爪：加消耗并通知监听
        await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate); // 固有
}

/// <summary>深化（稀有技能）：1 费。获得 2 层印记与 8 点格挡（升级后 3 层印记、11 点格挡）。</summary>
public class QianqiuDeepen() : QianqiuCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<QianqiuMarkPower>("Mark", 2m),
        new BlockVar(8, ValueProp.Move)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuMarkPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<QianqiuMarkPower>(choiceContext, Owner.Creature, DynamicVars["Mark"].BaseValue, Owner.Creature, this);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Mark"].UpgradeValueBy(1m);  // 2 → 3
        DynamicVars.Block.UpgradeValueBy(3m);     // 8 → 11
    }
}

/// <summary>化实（罕见技能）：1 费。选择手牌中的 1 张黑爪牌，移除其消耗（升级后 0 费）。</summary>
public class QianqiuSolidify() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel? card = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(SelectionScreenPrompt, 1),
            context: choiceContext, player: Owner,
            filter: c => QianqiuShadow.IsShadowTouched(c, Owner.Creature), source: this)).FirstOrDefault();
        if (card == null)
        {
            return;
        }
        card.RemoveKeyword(CardKeyword.Exhaust); // 移除消耗（黑爪牌不再消耗）
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1); // 1 费 → 0 费
}

/// <summary>贪心（罕见技能）：1 费。获得 8 点格挡，抽牌直到你抽到一张非技能牌（升级 11 点格挡）。</summary>
public class QianqiuGreedy() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        // 抽牌直到抽到非技能牌（参考原版攻击牌"劫掠"Pillage 的 do-while 抽法）
        CardModel? drawn;
        do
        {
            drawn = await CardPileCmd.Draw(choiceContext, Owner);
        }
        while (drawn != null && drawn.Type == CardType.Skill
               && CardPile.GetCards(Owner, PileType.Hand).Count() < CardPile.MaxCardsInHand);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m); // 8 → 11
}

/// <summary>黑盾（罕见技能）：X 费。获得 6 点格挡 X 次（升级后 X+1 次）。</summary>
public class QianqiuBlackShield() : QianqiuCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    // X 能量费用：打出时消耗全部能量（0 能量时可打出，无效果）
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int x = ResolveEnergyXValue();
        int times = IsUpgraded ? x + 1 : x;
        for (int i = 0; i < times; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：次数 X → X+1（由 OnPlay 中的 IsUpgraded 分支处理）。
    }
}

/// <summary>投掷药剂（罕见技能）：1 费，消耗。选择一名队友（含自己），恢复 10 点生命（升级后 14 点）。</summary>
public class QianqiuThrowPotion() : QianqiuCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(10m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 目标为所选队友/自己；多人时由玩家选择，单人自动指向自己。
        Creature target = cardPlay.Target ?? Owner.Creature;
        await CreatureCmd.Heal(target, DynamicVars.Heal.BaseValue, false);
    }
    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(4m); // 10 → 14
}

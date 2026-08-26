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
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>化形·大剑（罕见攻击）：2 能量 + 1 法力。对所有敌人造成 15 点伤害，给予 2 层易伤（升级 20 伤）。</summary>
public class QianqiuGreatsword() : QianqiuCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies), IShadowTouched
{
    public override int CanonicalStarCost => 1;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(15, ValueProp.Move),
        new PowerVar<VulnerablePower>("Vuln", 2m)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!).Execute(choiceContext);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, CombatState?.HittableEnemies, DynamicVars["Vuln"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5m); // 15 → 20
}

/// <summary>化形·傀儡（罕见技能）：2 能量 + 2 法力。召唤一个血量为自身最大生命值 20% 的傀儡（为你阻挡伤害）。可重复召唤，每次都是新傀儡（升级后 1 能量 + 2 法力）。</summary>
public class QianqiuPuppet() : QianqiuCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self), IShadowTouched
{
    public override int CanonicalStarCost => 2;
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int hp = (int)Math.Floor(Owner.Creature.MaxHp * 0.2m);
        // 每次召唤一个"新"傀儡（不改已有傀儡血量），并施加 DieForYouPower 让它为你挡伤。
        Creature pet = await PlayerCmd.AddPet<Osty>(Owner);
        await CreatureCmd.SetMaxAndCurrentHp(pet, hp);
        await PowerCmd.Apply<DieForYouPower>(new ThrowingPlayerChoiceContext(), pet, 1m, null, null);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1); // 2 费 → 1 费（法力仍 2）
}

/// <summary>傀儡回响（稀有能力）：2 能量 + 3 法力。你每拥有一个傀儡，你的黑爪牌会重放一次，重放的攻击与防御的数值减少40%（升级后 2 能量 + 2 法力）。</summary>
public class QianqiuPuppetEcho() : QianqiuCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override int CanonicalStarCost => 3;
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<QianqiuPuppetEchoPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    protected override void OnUpgrade() => UpgradeStarCostBy(-1); // 3 法力 → 2 法力
}

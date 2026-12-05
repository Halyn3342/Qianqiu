#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 化形·鞭子（罕见攻击，黑爪牌，X 费）：对所有敌人造成 6 点伤害 X 次（升级后 8 点伤害 X 次）。
/// X 费实现（参考原版旋风斩 Whirlwind）：覆写 <see cref="HasEnergyCostX"/> 并用 <see cref="ResolveEnergyXValue"/> 取出 X；
/// 基础耗能为 0，实际耗能由玩家在打出时选择的 X 决定。黑爪牌：实现 <see cref="IShadowTouched"/>。
/// </summary>
public class QianqiuWhip() : QianqiuCard(0,
    CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies), IShadowTouched
{
    // X 费（能量）
    protected override bool HasEnergyCostX => true;

    // 黑爪牌：消耗
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int x = ResolveEnergyXValue();
        if (x <= 0)
        {
            return;
        }
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(x)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m); // 6 → 8
}

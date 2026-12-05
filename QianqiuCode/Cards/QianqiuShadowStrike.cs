#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using System;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>影击（普通攻击）：1 费，造成 7 点伤害，再造成 1 次等同第一段实际伤害的伤害（第二段不再吃力量/看穿/易伤加成，升级后 9 伤）。</summary>
public class QianqiuShadowStrike() : QianqiuCard(1,
    CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        // 第一段：造成基础伤害，并读取其实际造成的伤害（含易伤等加成）。
        AttackCommand attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
        int firstHitDamage = attack.Results
            .SelectMany(r => r)
            .Sum(r => r.TotalDamage + r.OverkillDamage);
        // 第二段：复制第一段的实际伤害。用 Unpowered（同原版"万象斩"Omnislice），
        // 不再让力量、看穿、易伤等加成第二次叠乘，避免爆发失控。
        if (firstHitDamage > 0 && cardPlay.Target.IsAlive)
        {
            await DamageCmd.Attack(firstHitDamage)
                .Unpowered()
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m); // 7 → 9
}

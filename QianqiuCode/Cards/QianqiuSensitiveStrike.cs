#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 敏感打击（普通攻击）：1 费，造成 8 点伤害。识破意图：若目标意图为攻击，给予 1 层虚弱；
/// 否则给予 3 层看穿（升级后 11 点伤害、2 层虚弱 / 4 层看穿）。
/// </summary>
public class QianqiuSensitiveStrike() : QianqiuCard(1,
    CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new PowerVar<WeakPower>("Weak", 1m),
        new PowerVar<MoeNegiMod.Qianqiu.Powers.QianqiuPiercePower>("Pierce", 3m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<MoeNegiMod.Qianqiu.Powers.QianqiuPiercePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
        if (!cardPlay.Target.IsAlive)
        {
            return;
        }
        // 识破意图：要攻击 → 虚弱；不攻击 → 看穿
        if (cardPlay.Target.Monster?.IntendsToAttack == true)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target,
                DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        }
        else
        {
            await PowerCmd.Apply<MoeNegiMod.Qianqiu.Powers.QianqiuPiercePower>(choiceContext, cardPlay.Target,
                DynamicVars["Pierce"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);    // 8 → 11
        DynamicVars["Weak"].UpgradeValueBy(1m);   // 1 → 2
        DynamicVars["Pierce"].UpgradeValueBy(1m); // 3 → 4
    }
}

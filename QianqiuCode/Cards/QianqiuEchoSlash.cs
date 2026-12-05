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
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>回响斩（普通攻击）：0 能量 + 1 法力，造成 7 点伤害；打出后返回你的手牌（升级 10 伤）。</summary>
public class QianqiuEchoSlash() : QianqiuCard(0,
    CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override int CanonicalStarCost => 1;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }

    // 打出后返回手牌（参考原版"粒子墙" ParticleWall 的写法）
    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation loc = base.GetResultLocationForCardPlay();
        if (loc.pileType == PileType.Discard)
        {
            loc.pileType = PileType.Hand;
        }
        return loc;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m); // 7 → 10
    }
}

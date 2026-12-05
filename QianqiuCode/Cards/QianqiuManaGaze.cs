#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 法力凝视（普通技能）：0 能量 + 1 法力，保留。给予目标等于你当前法力 ×2 的看穿（升级后 ×3）。
/// "当前法力"按支付本牌费用之后计算。与满溢形成取舍：法力越多越强。
/// </summary>
public class QianqiuManaGaze() : QianqiuCard(0,
    CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    public override int CanonicalStarCost => 1;

    // 保留
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Multiplier", 2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<QianqiuPiercePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int stacks = Owner.PlayerCombatState.Stars * DynamicVars["Multiplier"].IntValue;
        if (stacks > 0 && cardPlay.Target != null)
        {
            await PowerCmd.Apply<QianqiuPiercePower>(choiceContext, cardPlay.Target,
                stacks, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars["Multiplier"].UpgradeValueBy(1m); // ×2 → ×3
}

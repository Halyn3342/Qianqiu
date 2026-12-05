using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Qianqiu.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 源流：罕见 能力牌，1 能量。法力上限 +2，并立即获得 2 点法力（升级后上限 +3、获得 3 点）。
/// </summary>
public class QianqiuFountain() : QianqiuCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StarsVar(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<QianqiuFountainPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 每层 +2 法力上限（Mana.GetMaxFor 按层数计算）
        await PowerCmd.Apply<QianqiuFountainPower>(choiceContext,
            Owner.Creature, 1m, Owner.Creature, this);
        // 升级：额外 +1 法力上限（合计 +3）
        if (IsUpgraded)
        {
            await PowerCmd.Apply<QianqiuMaxManaPower>(choiceContext,
                Owner.Creature, 1m, Owner.Creature, this);
        }
        // 上限提高后立即获得法力
        await PlayerCmd.GainStars(DynamicVars.Stars.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Stars.UpgradeValueBy(1m); // 立即获得的法力 2 → 3（上限 +3 由 OnPlay 中 IsUpgraded 处理）
    }
}

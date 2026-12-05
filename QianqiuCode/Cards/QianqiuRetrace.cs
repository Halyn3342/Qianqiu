using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MoeNegiMod.Qianqiu.Powers;
using System.Threading.Tasks;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 回溯（先古能力牌，古老牙齿升华读取所得）：1 费。
/// 本回合获得 5 点力量；获得 2 点永久力量；获得 1 层透支（下回合转为乏力，乏力本回合减少力量）。
/// 升级后改为本回合 5 点力量 + 3 点永久力量 + 1 层透支。
/// </summary>
public class QianqiuRetrace() : QianqiuCard(1,
    CardType.Power, CardRarity.Ancient,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<QianqiuRetraceUpPower>(),
        HoverTipFactory.FromPower<QianqiuOverdraftPower>(),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 本回合临时 +5 力量（回合结束回滚）
        await PowerCmd.Apply<QianqiuRetraceUpPower>(choiceContext,
            Owner.Creature, 5, Owner.Creature, this);
        // 本场战斗永久力量：基础 +2，升级 +3
        await PowerCmd.Apply<StrengthPower>(choiceContext,
            Owner.Creature, IsUpgraded ? 3 : 2, Owner.Creature, this);
        // 获得 1 层透支：下回合转为乏力
        await PowerCmd.Apply<QianqiuOverdraftPower>(choiceContext,
            Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 升级：永久力量 +2 → +3（由 OnPlay 中的 IsUpgraded 分支处理）。
    }
}

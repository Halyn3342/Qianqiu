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
using MegaCrit.Sts2.Core.Nodes.Combat;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 批发剧透（罕见技能）：X 费。对所有敌人施加 3 层看穿，共 X 次（升级后 X+1 次）。
/// X = 打出此牌时消耗的全部能量（原版 Whirlwind 的写法）。
/// </summary>
public class QianqiuSpoilerBulk() : QianqiuCard(0,
    CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<QianqiuPiercePower>("Pierce", 3m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<QianqiuPiercePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // X = 本次打出消耗的能量。升级后施加轮数 X → X+1（层数不变，仍为 3）。
        int x = ResolveEnergyXValue();
        int times = IsUpgraded ? x + 1 : x;
        if (times <= 0)
        {
            return;
        }

        var enemies = CombatState?.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
        {
            return;
        }

        // 每轮对所有可打击敌人施加 3 层看穿（层数 3 不变，仅轮数受 X 控制）。
        for (int i = 0; i < times; i++)
        {
            await PowerCmd.Apply<QianqiuPiercePower>(choiceContext,
                enemies, DynamicVars["Pierce"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：施加次数 X → X+1。次数在 OnPlay 的 IsUpgraded 判断中处理，这里不需要改变层数。
    }
}

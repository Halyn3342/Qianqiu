using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Relics;

/// <summary>
/// 洞察（普通，九千秋专属遗物；2026-12 由共享池移入）：战斗开始时，对所有敌人施加 3 层看穿。
/// </summary>
public class QianqiuInsight : QianqiuRelics
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<QianqiuPiercePower>()];

    public override async Task BeforeCombatStartLate()
    {
        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is not { Count: > 0 })
        {
            return;
        }
        await PowerCmd.Apply<QianqiuPiercePower>(new ThrowingPlayerChoiceContext(), enemies, 3, Owner.Creature, null);
    }
}

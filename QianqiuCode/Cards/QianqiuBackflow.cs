using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 回流：0 能量 + 2 法力。上回合每获得过或消耗过 1 点法力，获得 5 点格挡（一次）。
/// 升级后改为每 1 点法力获得 7 点格挡。
/// </summary>
public class QianqiuBackflow() : QianqiuCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // 法力费用 2
    public override int CanonicalStarCost => 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new StarsVar(1),
        new DynamicVar("PerMana", 5m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 上回合获得过 + 消耗过的法力总数（各取绝对值累加）
        int starsMovedLastTurn = CombatManager.Instance.History.Entries
            .OfType<StarsModifiedEntry>()
            .Where(e => e.Amount != 0 && e.Actor == Owner.Creature && e.HappenedLastPlayerTurn(Owner))
            .Sum(e => Math.Abs(e.Amount));
        int block = starsMovedLastTurn * (int)DynamicVars["PerMana"].BaseValue;
        await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay, false);
    }

    protected override void OnUpgrade() => DynamicVars["PerMana"].UpgradeValueBy(2m); // 5 → 7
}

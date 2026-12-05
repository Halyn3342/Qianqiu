using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace MoeNegiMod.Qianqiu.Relics;

/// <summary>
/// 新手攻略（罕见通用遗物）：每回合结束时抽 1 张牌。
/// </summary>
public class QianqiuNoviceGuide : QianqiuSharedRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Creature.Side)
        {
            await CardPileCmd.Draw(choiceContext, 1, Owner);
        }
    }
}

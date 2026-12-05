#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 回蓝药水（普通技能）：0 费，立即获得 1 点法力，下回合再获得 3 点法力（升级后下回合 4 点）。
/// 下回合获得法力：照搬原版"隐秘藏品(HiddenCache)"的写法 —— 用 <see cref="StarNextTurnPower"/>，
/// 该能力在玩家回合能量重置（AfterEnergyReset）时发放法力并自我移除。
/// 升级只提高下回合数值 3→4。
/// </summary>
public class QianqiuManaPotion() : QianqiuCard(0,
    CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new StarsVar(1),
        new PowerVar<StarNextTurnPower>(3m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainStars(DynamicVars.Stars.BaseValue, Owner);
        await PowerCmd.Apply<StarNextTurnPower>(choiceContext, Owner.Creature,
            DynamicVars["StarNextTurnPower"].BaseValue, Owner.Creature, this);
    }

    // 下回合 3 → 4
    protected override void OnUpgrade() => DynamicVars["StarNextTurnPower"].UpgradeValueBy(1m);
}

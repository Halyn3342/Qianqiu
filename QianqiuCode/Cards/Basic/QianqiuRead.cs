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

/// <summary>读取（初始技能牌）：0 费 + 1 法力。本回合获得 3 点力量，获得 1 层透支（升级后力量 4，透支不变）。</summary>
public class QianqiuRead() : QianqiuCard(0,
    CardType.Skill, CardRarity.Basic,
    TargetType.Self)
{
    // 法力费用 1（原版辉星机制：卡面左下角槽位显示，法力不够自动不可打）
    public override int CanonicalStarCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<QianqiuReadStrengthUpPower>("StrengthUp", 3m),
        new PowerVar<QianqiuReadStrengthDownPower>("StrengthDown", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<QianqiuReadStrengthUpPower>(),
        HoverTipFactory.FromPower<QianqiuOverdraftPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 本回合 +3 真实力量（蓄力，回合结束回滚）
        await PowerCmd.Apply<QianqiuReadStrengthUpPower>(choiceContext,
            Owner.Creature, DynamicVars["StrengthUp"].BaseValue, Owner.Creature, this);
        // 获得透支：下回合转化为乏力（乏力在本回合减少力量）
        await PowerCmd.Apply<QianqiuOverdraftPower>(choiceContext,
            Owner.Creature, DynamicVars["StrengthDown"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StrengthUp"].UpgradeValueBy(1m); // 力量 3 → 4（透支保持 1 层）
    }
}

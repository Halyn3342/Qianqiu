#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 经验药水（稀有技能）：X 费，消耗。选择一名友方玩家（含自己），
/// 提升其最大生命值 1 点，共 X 次（升级后每次提升 2 点，仍 X 次）。
/// 目标选择使用 TargetType.AnyPlayer（多人时由玩家选择一名玩家，单人自动指向自己）。
/// </summary>
public class QianqiuXpPotion() : QianqiuCard(0,
    CardType.Skill, CardRarity.Rare, TargetType.AnyPlayer)
{
    protected override bool HasEnergyCostX => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("MaxHpGain", 1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 目标为所选友方玩家（含自己）；极端情况下未选中时回退到自身。
        Creature target = cardPlay.Target ?? Owner.Creature;

        // X = 本次打出消耗的能量。升级后每次提升 2 点（而非 1 点），次数仍为 X。
        int x = ResolveEnergyXValue();
        int amount = IsUpgraded ? 2 : 1;
        for (int i = 0; i < x; i++)
        {
            await CreatureCmd.GainMaxHp(target, amount);
        }
    }

    protected override void OnUpgrade() => DynamicVars["MaxHpGain"].UpgradeValueBy(1m); // 1 → 2
}

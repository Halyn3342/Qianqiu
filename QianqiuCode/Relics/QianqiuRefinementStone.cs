#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace MoeNegiMod.Qianqiu.Relics;

/// <summary>
/// 精炼之石（商店/精英掉落通用遗物）：你每回合打出的第一张牌费用-1。
/// </summary>
public class QianqiuRefinementStone : QianqiuSharedRelic
{
    private int _cardsPlayedThisTurn;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!ShouldModifyCost(card) || !IsEligible(card))
        {
            return false;
        }
        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))
        {
            _cardsPlayedThisTurn = 0;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!CombatManager.Instance.IsInProgress || cardPlay.IsAutoPlay || cardPlay.Card.Owner != Owner)
        {
            return Task.CompletedTask;
        }
        // 只有"耗能 ≥2"的牌才会用掉本回合的减费机会
        if (IsEligible(cardPlay.Card))
        {
            _cardsPlayedThisTurn++;
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// 是否符合条件：非 X 费，且不计全局减费（包括本遗物）时耗能 ≥2。
    /// 用 CostModifiers.Local 读取，判断与计数用同一个值，避免"减完费变成 1 费后又不算"的不一致。
    /// </summary>
    private static bool IsEligible(CardModel card)
    {
        return !card.EnergyCost.CostsX
            && card.EnergyCost.GetWithModifiers(MegaCrit.Sts2.Core.Entities.Cards.CostModifiers.Local) >= 2;
    }

    private bool ShouldModifyCost(CardModel card)
    {
        if (!CombatManager.Instance.IsInProgress || card.Owner.Creature != Owner.Creature)
        {
            return false;
        }
        if (_cardsPlayedThisTurn != 0)
        {
            return false; // 只作用于每回合第一张耗能 ≥2 的牌
        }
        return card.Pile?.Type is PileType.Hand or PileType.Play;
    }
}

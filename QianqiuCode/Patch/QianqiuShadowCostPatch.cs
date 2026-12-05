using System;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Patch;

/// <summary>
/// 黑爪机制：能量不足时可用"法力（辉星）"按 1 法力 = 1 能量 抵扣。
///
/// STS2 原版只有一条 per-player 的 `ShouldPayExcessEnergyCostWithStars` 钩子（2 法力 = 1 能量），
/// 且不区分是哪张卡，无法满足"仅黑爪牌、且 1:1 抵扣、能量足够时仍优先用能量"。
/// 因此这里直接补丁卡牌费用的两个判定点：
///   * <see cref="PlayerCombatState.HasEnoughResourcesFor"/>  —— 可玩性判定
///   * <see cref="CardModel.SpendResources"/>                 —— 实际扣费
/// 二者都按"黑爪牌"（QianqiuShadow.IsShadowTouched）拦截，把"能量费用超出当前能量的差额"
/// 以 1:1 转成法力需求/消耗；能量足够时二者的结果与原版一致（能量优先）。
/// 因为只改这两个判定点，不动 SkyEnergyCost/StarsUsage 之类的持续来源，所以不会影响
/// 其它卡牌与"能量够仍用能量"的行为。
/// </summary>
[HarmonyPatch(typeof(PlayerCombatState), "HasEnoughResourcesFor")]
public static class QianqiuShadowPlayablePatch
{
    /// <summary>
    /// 黑爪牌可玩性：在能量不足时允许把差额用法力补上（1 法力 = 1 能量）。
    /// 能量足够时结果与原版一致。
    /// <para>
    /// 注意：原版 <see cref="PlayerCombatState.HasEnoughResourcesFor"/> 返回 <c>reason == None</c>，
    /// 而 Postfix 只能修改 out 参数、不能改返回值；若不修正返回值，黑爪牌在能量不足时
    /// 原版返回 false（EnergyCostTooHigh）但 reason 被我们清掉 → 判定不一致（UI 与打出流程
    /// 各自读到不同结果 → "黑爪牌无法打出/无法进入结算"）。这里用 ref __result 同步返回值。
    /// </para>
    /// <para>只清除/重算资源相关位（能量、法力），保留其他不可玩原因（Unplayable 关键字、Hook 阻止等）。</para>
    /// </summary>
    static void Postfix(PlayerCombatState __instance, CardModel card, ref UnplayableReason reason, ref bool __result)
    {
        var creature = card.Owner?.Creature;
        if (creature == null || !QianqiuShadow.IsShadowTouched(card, creature))
        {
            return;
        }
        int energy = (int)__instance.Energy;
        int stars = (int)__instance.Stars;
        int starCost = Math.Max(0, card.GetStarCostWithModifiers());

        int starNeed;
        if (card.EnergyCost.CostsX)
        {
            // X 费黑爪牌（如鞭打）：X = 当前能量；能量为 0 时可用法力 1:1 作 X。
            // 因此法力需求 = 自身法力费 +（0 能量时至少 1 法力才能让 X>0）。
            starNeed = starCost;
            if (energy <= 0 && stars > 0)
            {
                // 有法力时允许打出：至少消耗 1 法力作 X。
                starNeed += Math.Max(1, Math.Min(stars, 99));
            }
            else if (energy <= 0)
            {
                starNeed += 1; // 无能量也无法力：不可打（否则打出后无效果）
            }
        }
        else
        {
            int energyCost = Math.Max(0, card.EnergyCost.GetWithModifiers(CostModifiers.All));
            // 能量够：只需付自身的法力费；不够：多出的能量按 1:1 转成法力需求。
            starNeed = starCost + (energyCost > energy ? energyCost - energy : 0);
        }

        // 只重算资源相关位，保留其它不可玩原因。
        reason &= ~(UnplayableReason.EnergyCostTooHigh | UnplayableReason.StarCostTooHigh);
        if (starNeed > stars)
        {
            reason |= UnplayableReason.StarCostTooHigh;
        }
        __result = reason == UnplayableReason.None; // 返回值与 reason 保持一致
    }
}

/// <summary>
/// 黑爪牌实际扣费：把"能量不足的差额"改为用 1:1 法力扣。
/// 替换原版计算（原版对这类卡会因能量不够而直接按全额能量扣、导致法力少扣/能量为负）。
/// </summary>
[HarmonyPatch(typeof(CardModel), "SpendResources")]
public static class QianqiuShadowSpendResourcesPatch
{
    static bool Prefix(CardModel __instance, ref Task<(int, int)> __result)
    {
        var creature = __instance.Owner?.Creature;
        if (creature == null || !QianqiuShadow.IsShadowTouched(__instance, creature))
        {
            return true; // 非黑爪牌，走原版逻辑
        }
        __result = SpendShadow(__instance);
        return false; // 黑爪牌由本方法接管
    }

    private static async Task<(int, int)> SpendShadow(CardModel card)
    {
        var pcs = card.Owner.PlayerCombatState;
        int energy = (int)pcs.Energy;
        int stars = (int)pcs.Stars;
        int starsToSpend = Math.Max(0, card.GetStarCostWithModifiers());

        // --- X 费黑爪牌（如鞭打）：X = 当前能量；能量为 0 但有法力时，用法力 1:1 作 X。
        // 原版 GetAmountToSpend 对 X 费卡返回当前能量，0 能量时 X=0 → "打出后无效果"。
        if (card.EnergyCost.CostsX)
        {
            int x = energy;
            if (x <= 0 && stars > 0)
            {
                x = Math.Min(stars, 99); // 1 法力 = 1 能量
                starsToSpend += x;
            }
            card.EnergyCost.CapturedXValue = x;
            if (energy > 0)
            {
                CombatManager.Instance.History.EnergySpent(card.CombatState, energy, card.Owner);
                pcs.LoseEnergy(energy);
                await Hook.AfterEnergySpent(card.CombatState, card, energy);
            }
            else
            {
                await Hook.AfterEnergySpent(card.CombatState, card, 0);
            }
            card.LastStarsSpent = starsToSpend;
            if (starsToSpend > 0)
            {
                pcs.LoseStars(starsToSpend);
                await Hook.AfterStarsSpent(card.Owner.Creature.CombatState, starsToSpend, card.Owner);
            }
            return (energy, starsToSpend);
        }

        // --- 普通（非 X 费）黑爪牌：能量不足差额用法力 1:1 抵扣 ---
        int energyToSpend = card.EnergyCost.GetAmountToSpend();
        if (energyToSpend > energy)
        {
            starsToSpend += energyToSpend - energy;
            energyToSpend = energy;
        }
        if (energyToSpend > 0)
        {
            CombatManager.Instance.History.EnergySpent(card.CombatState, energyToSpend, card.Owner);
            pcs.LoseEnergy(Math.Max(0, energyToSpend));
        }
        await Hook.AfterEnergySpent(card.CombatState, card, energyToSpend);

        card.LastStarsSpent = starsToSpend;
        if (starsToSpend > 0)
        {
            pcs.LoseStars(starsToSpend);
            await Hook.AfterStarsSpent(card.Owner.Creature.CombatState, starsToSpend, card.Owner);
        }

        return (energyToSpend, starsToSpend);
    }
}

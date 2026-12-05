#nullable enable
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Api;

/// <summary>
/// 卡牌条件判断用的战斗查询（都基于战斗历史，不需要额外的标记能力）。
/// </summary>
public static class QianqiuCombatQueries
{
    /// <summary>本回合该生物是否失去过生命（未被格挡的伤害 &gt; 0）。写法同原版"怨恨"(Spite)。</summary>
    public static bool LostHpThisTurn(Creature creature)
    {
        return CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>()
            .Any(e => e.HappenedThisTurn(creature.CombatState) && e.Receiver == creature && e.Result.UnblockedDamage > 0);
    }

    /// <summary>满溢：玩家当前法力是否已达到上限。</summary>
    public static bool IsManaFull(Player player)
    {
        return player.PlayerCombatState.Stars >= Mana.GetMaxFor(player);
    }

    /// <summary>该玩家消耗牌堆中的黑爪牌数量（泥淖之爪用；写法同原版"灰烬打击"按消耗牌堆计数）。</summary>
    public static int ShadowCardsInExhaustPile(Player player)
    {
        return PileType.Exhaust.GetPile(player).Cards.Count(c => QianqiuShadow.IsShadowTouched(c, player.Creature));
    }
}

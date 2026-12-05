#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Qianqiu.Powers;

namespace MoeNegiMod.Qianqiu.Api;

/// <summary>
/// 预知 N（天书《天命攻略》）：查看抽牌堆顶部的 N 张牌，把其中任意张放入弃牌堆。
/// <para>
/// 放入弃牌堆用原版 <see cref="CardCmd.Discard(PlayerChoiceContext, IEnumerable{CardModel})"/>，
/// 所以会正常触发"弃牌"相关的钩子（如奇巧），与原版的弃牌概念一致。
/// 抽牌堆不足 N 张时只看现有的牌，不会洗牌。
/// </para>
/// </summary>
public static class QianqiuForesight
{
    private sealed class TurnCounter
    {
        public int Round = -1;
        public int Discarded;
    }

    // 按玩家记录"本回合通过预知丢弃的牌数"（弱引用，不跨战斗泄漏）
    private static readonly ConditionalWeakTable<Player, TurnCounter> _counters = new();

    /// <summary>本回合该玩家通过预知丢弃过的牌数（天命攻略用）。</summary>
    public static int DiscardedThisTurn(Player player)
    {
        if (!_counters.TryGetValue(player, out TurnCounter? c))
        {
            return 0;
        }
        int round = player.Creature.CombatState?.RoundNumber ?? -1;
        return c.Round == round ? c.Discarded : 0;
    }

    /// <summary>执行预知 N，返回本次丢弃的牌数。</summary>
    public static async Task<int> Foresee(PlayerChoiceContext context, Player player, int count)
    {
        if (count <= 0)
        {
            return 0;
        }
        // 抽牌堆顶部 = Cards 的开头（原版 CardPilePosition.Top 取 FirstOrDefault）
        List<CardModel> top = PileType.Draw.GetPile(player).Cards.Take(count).ToList();
        if (top.Count == 0)
        {
            return 0;
        }

        List<CardModel> toDiscard = (await CardSelectCmd.FromSimpleGrid(
            context, top, player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 0, top.Count))).ToList();
        if (toDiscard.Count == 0)
        {
            return 0;
        }

        await CardCmd.Discard(context, toDiscard);

        // 记账：本回合预知丢弃数
        TurnCounter counter = _counters.GetValue(player, _ => new TurnCounter());
        int round = player.Creature.CombatState?.RoundNumber ?? -1;
        if (counter.Round != round)
        {
            counter.Round = round;
            counter.Discarded = 0;
        }
        counter.Discarded += toDiscard.Count;

        // 已知结局：每丢弃 1 张，给予随机敌人看穿
        decimal pierce = player.Creature.GetPowerAmount<QianqiuKnownEndingPower>();
        if (pierce > 0)
        {
            for (int i = 0; i < toDiscard.Count; i++)
            {
                IReadOnlyList<Creature>? enemies = player.Creature.CombatState?.HittableEnemies;
                if (enemies == null || enemies.Count == 0)
                {
                    break;
                }
                Creature target = player.RunState.Rng.CombatTargets.NextItem(enemies)!;
                await PowerCmd.Apply<QianqiuPiercePower>(context, target, pierce, player.Creature, null);
            }
        }

        return toDiscard.Count;
    }
}

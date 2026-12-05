#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Powers;

/// <summary>
/// 预判·下一回合黑爪攻击牌（能力标识）：我方回合开始时，将 Amount 张随机黑爪攻击牌加入手牌，随后移除自身。
/// 复数张预判打击会合并层数（Amount = 本回合累计打出的张数），触发时一次生成 Amount 张，
/// 而不是分到接下来几个回合各 1 张。
/// </summary>
public sealed class QianqiuPreemptiveStrikePower : QianqiuPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side)
        {
            return;
        }

        // 黑爪攻击牌池：刺击/火枪/弩箭/斩斧/长枪。
        CardModel[] options =
        [
            ModelDb.Card<QianqiuStab>(),
            ModelDb.Card<QianqiuLance>(),
            ModelDb.Card<QianqiuCrossbow>(),
            ModelDb.Card<QianqiuAxe>(),
            ModelDb.Card<QianqiuMusket>(),
        ];

        // 生成 Amount 张（复数张预判合并后的层数 = 张数），同回合一起到手
        for (int i = 0; i < Amount; i++)
        {
            CardModel model = Owner.Player.PlayerRng.Transformations.NextItem(options);
            // 用战斗卡池创建（带 CardScope），否则手牌无法识别、卡片会卡在空中。
            CardModel card = Owner.CombatState.CreateCard(model, Owner.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner.Player);
        }

        await PowerCmd.Remove(this);
    }
}

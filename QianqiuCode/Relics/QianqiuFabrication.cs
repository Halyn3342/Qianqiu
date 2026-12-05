using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Qianqiu.Cards;

namespace MoeNegiMod.Qianqiu.Relics;

/// <summary>
/// 捏造（罕见，九千秋专属遗物；2026-12 由共享池移入）：战斗开始时获得 2 张随机的黑爪牌
/// （刺击/盾化/长枪/弩箭/斩斧/火枪，且互不重复）。
/// 黑爪牌注册在角色卡池 QianqiuCardPool，并不在 QianqiuTokenPool 中，
/// 所以这里直接从 6 张黑爪牌卡片模型中随机抽取，而不是向卡池查询。
/// <para>
/// 注意：必须用 CombatState.CreateCard + AddGeneratedCardToCombat（与原版遗物/暴雨一致），
/// 不能用 RunState.CreateCard + 普通 Add——那样生成的牌没有绑定战斗状态/生成历史，
/// 会导致"打出后无法进入结算"、"手牌中有该牌无法结束回合"。
/// </para>
/// </summary>
public class QianqiuFabrication : QianqiuRelics
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task BeforeCombatStartLate()
    {
        // 6 张黑爪牌：刺击/盾化/长枪/弩箭/斩斧/火枪。
        List<CardModel> options =
        [
            ModelDb.Card<QianqiuStab>(),
            ModelDb.Card<QianqiuShield>(),
            ModelDb.Card<QianqiuLance>(),
            ModelDb.Card<QianqiuCrossbow>(),
            ModelDb.Card<QianqiuAxe>(),
            ModelDb.Card<QianqiuMusket>(),
        ];

        for (int i = 0; i < 2 && options.Count > 0; i++)
        {
            CardModel model = Owner.PlayerRng.Transformations.NextItem(options)!;
            options.Remove(model);
            CardModel card = Owner.Creature.CombatState!.CreateCard(model, Owner);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
    }
}

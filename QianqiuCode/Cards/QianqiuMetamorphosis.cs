#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MoeNegiMod.Qianqiu.Cards;

/// <summary>
/// 化形术：0 能量 + 1 法力。选择一张手牌，再从长枪/弩箭/斩斧/火枪等黑爪牌中选择一张，将该牌变化为所选黑爪牌。
/// 升级后变化出的黑爪牌获得强化（+），数量不再增加。
/// </summary>
public class QianqiuMetamorphosis() : QianqiuCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // 法力费用 1
    public override int CanonicalStarCost => 1;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 第一步：选择手牌中的 1 张（可变换的）
        CardModel[] cards = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(SelectionScreenPrompt, 1),
            context: choiceContext, player: Owner,
            filter: c => c.IsTransformable, source: this)).ToArray();
        if (cards.Length == 0)
        {
            return;
        }

        // 第二步：先为玩家实例化黑爪选项（canonical 无法在选择界面渲染，必须生成战斗实例），
        // 再让玩家从网格中选择一张并变化。
        CardModel[] optionModels =
        [
            ModelDb.Card<QianqiuLance>(),
            ModelDb.Card<QianqiuCrossbow>(),
            ModelDb.Card<QianqiuAxe>(),
            ModelDb.Card<QianqiuMusket>(),
            ModelDb.Card<QianqiuGreatsword>(),
            ModelDb.Card<QianqiuPuppet>(),
            ModelDb.Card<QianqiuWhip>(),
            ModelDb.Card<QianqiuOneHand>(),
            ModelDb.Card<QianqiuBigShield>()
        ];
        CardModel[] options = optionModels.Select(c => CombatState!.CreateCard(c, Owner)).ToArray();
        foreach (CardModel card in cards)
        {
            CardModel? chosen = (await CardSelectCmd.FromSimpleGrid(
                choiceContext, options, Owner, new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1))).FirstOrDefault();
            if (chosen == null)
            {
                continue;
            }
            if (IsUpgraded)
            {
                CardCmd.Upgrade(chosen); // 升级：变化出的黑爪牌获得强化（+）
            }
            await CardCmd.Transform(card, chosen);
            // 变为黑爪牌：通知"精通"等监听（变为黑爪）。
            QianqiuShadow.Enchant(chosen, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：变化出的黑爪牌获得强化（+），不再提升变化牌数量（由 OnPlay 中的 IsUpgraded 分支处理）。
    }
}

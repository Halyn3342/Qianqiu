using BaseLib.Abstracts;
using Godot;
using MoeNegiMod.Qianqiu.Cards;
using MoeNegiMod.Qianqiu.Extensions;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace MoeNegiMod.Qianqiu.Character;

public class QianqiuCardPool : CustomCardPoolModel
{
    public override string Title => Qianqiu.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "Charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Charui/text_energy.png".ImagePath();

    /// <summary>
    /// 在本池中、但不进奖励/商店/尘封魔典的牌（代码保留，删掉对应行即可恢复）：
    /// - 游戏结束！：只能通过"启示录"直接创建获得。
    /// - 9 张化形黑爪牌：只能通过化形术、虚实转换、暴雨、捏造、早有准备等方式获得。
    /// - 2026-12 平衡调整移出卡池的 6 张：月光、回响、强化药剂、破甲、化实、千变万化；以及连击。
    /// </summary>
    private static readonly HashSet<System.Type> ExcludedFromRewards =
    [
        typeof(QianqiuGameOver),
        // 化形黑爪牌（Token 性质）
        typeof(QianqiuCrossbow), typeof(QianqiuLance), typeof(QianqiuMusket),
        typeof(QianqiuAxe), typeof(QianqiuOneHand), typeof(QianqiuGreatsword),
        typeof(QianqiuBigShield), typeof(QianqiuWhip), typeof(QianqiuPuppet),
        // 移出卡池
        typeof(QianqiuResonance), typeof(QianqiuEcho), typeof(QianqiuFortifyPotion),
        typeof(QianqiuArmorBreak), typeof(QianqiuSolidify), typeof(QianqiuTransformative),
        // 2026-12-07：连击与普通卡多重刺击定位重复（只是数值差异），移出卡池
        typeof(QianqiuComboStrike),
    ];

    protected override IEnumerable<CardModel> FilterThroughEpochs(UnlockState unlockState, IEnumerable<CardModel> cards)
        => cards.Where(c => !ExcludedFromRewards.Contains(c.GetType()));

    /* These HSV values will determine the color of your card back.
	They are applied as a shader onto an already colored image,
	so it may take some experimentation to find a color you like.
	Generally they should be values between 0 and 1. */
    public override float H => 0.95f;
    public override float S => 0.98f;
    public override float V => 0.7f;

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
	{
		//This will attempt to load Oddmelt/images/cards/frame.png
		return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
	}*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("840240");
    public override Color EnergyOutlineColor => new("651565");

    public override bool IsColorless => false;
}

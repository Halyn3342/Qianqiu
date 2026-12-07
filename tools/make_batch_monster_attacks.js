// 攻击牌重做：谁、用什么、对谁做了什么 + 原版怪物（monsters.js）。生成 build/batch_monster_attacks.json
// 已测过的：回响斩、突刺（monster_test2）；多重刺击、敏感打击（monster_test）；片手用用户局部重绘版。
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";
const MANA = "glowing blue and violet four-pointed star shaped mana sparks";

const cards = {
  qianqiu_stab: { title: "刺击", char: "full", scene: `1girl, solo, dynamic pose, ${RIB}, 1.3::one ribbon hardens into a sharp black spike and stabs ${M.two_tailed_rat}::, the rat squeaking and jumping back, impact burst, ${G}, warm orange and plum background` },
  qianqiu_sever: { title: "斩断", char: "full", scene: `1girl, solo, mid-spin, ${RIB}, 1.3::a ribbon becomes a wide black blade and cuts ${M.living_shield} cleanly in half::, wood chips and leaves flying, a clean glowing cut line, ${G}, emerald and dark violet background` },
  qianqiu_mana_drain: { title: "法力汲取", char: "full", scene: `1girl, solo, one hand raised, ${RIB}, 1.3::a ribbon spike pierces ${M.toadpole} and ${MANA} stream out of the wound along the ribbon into her raised hand::, ${G}, deep blue and teal background` },
  qianqiu_siphon: { title: "吸取", char: "full", scene: `1girl, solo, ${RIB}, 1.3::two ribbon spikes stab ${M.fogmog} at once and drain it::, ${MANA} and green fog flowing back along the ribbons into her, the blob shrinking, ${G}, olive green and violet background` },
  qianqiu_surprise_strike: { title: "突袭", char: "full", scene: `1girl, solo, 1.3::she drops down from above behind ${M.gremlin_merc}::, the mercenary looking back in shock too late, ${RIB}, a ribbon spike striking its back, ${MANA} scattering, ${G}, night blue and amber background` },
  qianqiu_forestall: { title: "料敌先机", char: "full", scene: `1girl, solo, calm expression, ${M.flail_knight} raises its flail to attack her, 1.3::before the flail comes down her ribbon spike already strikes the knight's chest::, a faint purple prediction afterimage of the flail swing, ${RIB}, ${G}, steel grey and crimson background` },
  qianqiu_counter_strike: { title: "反击", char: "full", scene: `1girl, solo, ${M.frog_knight}, 1.3::the frog knight thrusts a long golden trident at her and one of her black ribbons wraps around the trident shaft and stops it::, 1.3::at the same time a second ribbon strikes back as a black spike into the frog knight's chest::, sparks at the block, ${RIB}, ${G}, deep green and magenta background` },
  qianqiu_glint: { title: "灵光", char: "full", scene: `1girl, solo, dynamic pose, ${RIB}, 1.2::a ribbon spike strikes ${M.spiny_toad}::, 1.3::then a bright purple and blue beam of mana light shoots from her outstretched hand into the toad::, glowing card-shaped sparks orbiting her, ${G}, indigo and cyan background` },
  qianqiu_cognition_harvest: { title: "认知收割", char: "full", scene: `1girl, solo, she holds open a red thread-bound book, ${RIB}, 1.3::a ribbon becomes a huge black scythe blade and reaps ${M.scroll_of_biting}::, glowing purple eye-shaped marks on the scroll shattering, torn paper pieces flying, ${G}, purple and gold background` },
  qianqiu_shadow_strike: { title: "影击", char: "full", scene: `1girl, solo, ${RIB}, 1.3::she strikes ${M.eye_with_teeth} with a ribbon spike, and a translucent dark purple shadow copy of the same ribbon strikes the same spot right after::, double impact, ${G}, slate grey and amber background` },
  qianqiu_blood_blade: { title: "血刃", char: "full", scene: `1girl, solo, a small cut on her arm, ${RIB}, 1.3::her blood flows along a ribbon and forms a crimson glowing blade edge, she slashes ${M.sewer_clam}::, red blood arc, ${G}, black and crimson background` },
  qianqiu_blood_falls: { title: "血瀑", char: "full", scene: `1girl, solo, epic scale, 1.2::she floats high above, wounded, hair flowing::, ${RIB}, 1.4::a huge waterfall of glowing crimson blood energy crashes down from her ribbons onto ${M.mawler}::, three giant red blade waves inside the torrent, red splashes everywhere, dramatic, ${G}, crimson and black background with red moon` },
  qianqiu_thousand_strike: { title: "千段击", char: "full", scene: `1girl, solo, 1.4::from above, high angle looking down::, she leaps above the battlefield, ${RIB}, 1.3::dozens of ribbons stretch downward and rain as sharp black spikes onto ${M.bowlbug} on the ground below::, motion trails pointing down, many impact craters, bugs scattering, ${G}, violet and orange background` },
  qianqiu_whip: { title: "化形·鞭子", char: "full", scene: `1girl, solo, spinning, ${RIB}, 1.3::one ribbon becomes a long black segmented whip and lashes in a wide circle across a row of ${M.louse_progenitor}, three of them::, whip crack sparks on each, ${G}, orange and dark brown background` },
  qianqiu_lance: { title: "化形·火枪", char: "full", scene: `1girl, solo, aiming, 1.4::she holds a long black rifle with both hands, shouldering it and aiming forward at the viewer's right::, the rifle made of hardened black ribbons from her back, ${RIB}, 1.3::muzzle flash and a glowing red bullet hitting ${M.axebot}::, the robot's armor pierced, ${G}, rust orange and navy background` },
  qianqiu_crossbow: { title: "化形·弩箭", char: "full", scene: `1girl, solo, ${RIB}, 1.3::the ribbons form a giant black crossbow on her shoulder with taut string, she fires a heavy black bolt::, 1.3::the bolt flies with a shockwave and nails ${M.thieving_hopper} to a wall::, the stolen sack dropping, ${G}, teal and yellow background` },
  qianqiu_greatsword: { title: "化形·大剑", char: "full", scene: `1girl, solo, low angle, ${RIB}, 1.4::the ribbons form a giant black greatsword taller than her, she swings it down in a huge horizontal arc::, 1.2::hitting ${M.cultist} and ${M.sneaky_gremlin} at once::, ground shockwave, ${G}, crimson and slate background` },
  qianqiu_axe: { title: "化形·斩斧", char: "full", scene: `1girl, solo, jumping, ${RIB}, 1.4::the ribbons form a huge black battle axe, she brings it down overhead with both hands::, 1.3::onto the head of ${M.tunneler} as it bursts from the ground::, cracked earth, debris, ${G}, brown and violet background` },
};
const DROP = ["held weapon", "holding weapon"];
cards.qianqiu_lance.negDrop = DROP; cards.qianqiu_axe.negDrop = DROP; cards.qianqiu_greatsword.negDrop = DROP;
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_monster_attacks.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

// monster_attacks 里没过的 9 张重做。生成 build/batch_monster_redo.json
// 共同问题：她和敌人之间的动作没连上。改法：动作写在最前面并加权，敌人写大、写近，丝带要"从她背后一直连到敌人身上"。
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";
const MANA = "glowing blue and violet four-pointed star shaped mana sparks";
const LINK = "the ribbon clearly connects from her back to the enemy";

const cards = {
  qianqiu_mana_drain: { title: "法力汲取", char: "full", scene: `1girl, solo, 1.4::a black ribbon from her back stabs deep into the side of ${M.toadpole}::, ${LINK}, 1.3::a stream of ${MANA} flows out of the wound back along the ribbon into her open palm::, the tadpole large and close, ${RIB}, ${G}, deep blue and teal background` },
  qianqiu_siphon: { title: "吸取", char: "full", scene: `1girl, solo, 1.4::two black ribbons from her back pierce ${M.fogmog} like straws::, ${LINK}, 1.3::glowing green and blue energy is sucked up through the ribbons toward her::, the blob shriveling, ${RIB}, no sword, ${G}, olive green and violet background`, negDrop: [] },
  qianqiu_surprise_strike: { title: "突袭", char: "full", scene: `1girl, solo, 1.3::view from behind ${M.gremlin_merc}, the mercenary in the foreground with its back to the viewer::, 1.4::she appears suddenly from the shadows above it and a black ribbon spike strikes the back of its hood::, the mercenary only now turning its head in shock, ${RIB}, ${MANA}, ${G}, night blue and amber background` },
  qianqiu_forestall: { title: "料敌先机", char: "full", scene: `1girl, solo, ${M.flail_knight} on the right with the flail raised high above its head, frozen mid-swing, 1.4::her black ribbon spike has already pierced the knight's chest armor before the flail falls::, ${LINK}, cracks in the armor, 1.2::a faint translucent purple ghost image showing where the flail would have landed::, ${RIB}, ${G}, steel grey and crimson background` },
  qianqiu_counter_strike: { title: "反击", char: "full", scene: `1girl, solo, ${M.frog_knight} lunges at her with its trident, 1.4::one black ribbon from her back coils around the trident and stops its tip right in front of her::, 1.4::and a second black ribbon spike hits the frog knight in the chest::, two ribbons, block and strike at once, sparks, ${RIB}, ${G}, deep green and magenta background` },
  qianqiu_shadow_strike: { title: "影击", char: "full", scene: `1girl, solo, 1.4::she lunges and a black ribbon spike hits ${M.eye_with_teeth} hard in its big eye::, 1.4::a translucent purple shadow clone of her stands right behind her, copying the same pose and hitting the same spot::, two overlapping impacts, the flower monster recoiling, ${RIB}, ${G}, slate grey and amber background` },
  qianqiu_blood_blade: { title: "血刃", char: "full", scene: `1girl, solo, dynamic slash, 1.3::a black ribbon from her back is coated in glowing crimson blood, forming a long red blade::, 1.4::she slashes ${M.sewer_clam} and the red blade cuts across its shell::, a bright red slash trail, blood droplets, a thin cut on her own arm, ${RIB}, ${G}, black and crimson background` },
  qianqiu_blood_falls: { title: "血瀑", char: "full", scene: `1girl, solo, epic scale, 1.2::she floats high in the upper left, arms spread::, 1.4::her black ribbons spread wide like wings and pour a massive waterfall of glowing crimson energy down from the ribbons onto ${M.mawler}::, the torrent hitting the monster with three blade-shaped red waves, huge red splashes, ${RIB}, ${G}, crimson and black background with a red moon` },
  qianqiu_crossbow: { title: "化形·弩箭", char: "full", scene: `1girl, solo, 1.3::her black ribbons form a large black crossbow with a bow arm and a taut string, mounted on her shoulder, she aims down its length::, 1.4::a heavy black bolt flies with a shockwave ring and hits ${M.thieving_hopper} in the chest, knocking it back::, the hopper large in frame, the stolen sack flying, ${RIB}, ${G}, teal and yellow background`, negDrop: ["held weapon", "holding weapon"] },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_monster_redo.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

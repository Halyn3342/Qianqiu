// 测试第二批：更多原版怪物（monsters.js 新增条目）配攻击牌。生成 build/batch_monster_test2.json
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";

const cards = {
  qianqiu_echo_slash: { title: "回响斩", char: "full", scene: `1girl, solo, dynamic pose, ${RIB}, 1.3::one ribbon hardens into a curved black blade and slashes ${M.sneaky_gremlin}::, 1.2::a translucent purple echo of the same slash repeats a moment later along the same arc::, double slash marks, the gremlin knocked back dropping its dagger, ${G}, crimson and dark purple background` },
  qianqiu_thrust: { title: "突刺", char: "full", scene: `1girl, solo, lunging forward, foreshortening toward the viewer, ${RIB}, 1.3::one ribbon shoots straight forward as a long black spear and pierces the shell of ${M.chomper}::, cracks spreading across the golden shell, teal sparks, ${G}, teal and gold background` },
  qianqiu_thousand_strike: { title: "千段击", char: "full", scene: `1girl, solo, 1.2::she floats above, seen from below::, ${RIB}, 1.3::dozens of ribbons spread out from her back and rain down as sharp black spikes onto ${M.bowlbug} below::, the bugs scattering in panic, many impact points and bursts of dust, ${G}, violet and orange sunset background` },
  qianqiu_counter_strike: { title: "反击", char: "full", scene: `1girl, solo, ${M.frog_knight} thrusts its trident at her, 1.3::a ribbon from her back blocks the trident and another ribbon strikes back as a spike into the frog knight's chest at the same moment::, sparks at the block, the frog knight surprised, ${RIB}, ${G}, deep green and magenta background` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_monster_test2.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

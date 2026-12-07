// 测试：把敌人换成原版风格的怪物（见 monsters.js）。生成 build/batch_monster_test.json
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";

const cards = {
  qianqiu_sensitive_strike: { title: "敏感打击", char: "full", scene: `1girl, solo, side view, dynamic pose, ${RIB}, 1.3::one ribbon hardens into a sharp spike and strikes the side of the waist of ${M.cultist}::, 1.2::the weak point marked with a glowing purple crosshair::, glitch error pixels bursting out of the hit point, the cultist recoiling, ${G}, gold and dark teal background` },
  qianqiu_multi_stab: { title: "多重刺击", char: "full", scene: `1girl, solo, 1.3::from above, high angle looking down::, she stands at the center, ${RIB}, 1.3::several ribbons lash out as sharp spikes and stab ${M.leaf_slime} in front of her multiple times::, several impact points on the slime, splashing slime droplets, cracked stone floor, ${G}, teal and dark blue background` },
  qianqiu_one_hand: { title: "化形·片手", char: "full", scene: `1girl, solo, battle stance, ${RIB}, 1.3::the ribbons form a broad short black sword on her right side, the sword blade clearly visible and pointing at the enemy::, 1.2::and a round black shield on her left side::, sword and shield, she blocks ${M.fat_gremlin} with the ribbon shield while the ribbon sword slashes it, sparks at the block, ${G}, slate blue and violet background` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_monster_test.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

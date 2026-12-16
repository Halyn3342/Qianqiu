// 技能测试第二轮：防御（换非人形怪，避免服装串到她身上）、黑化形态（站姿 + 仰拍 + 丝带如翼）。生成 build/batch_skill_test2.json
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";
const MANA = "glowing blue and violet four-pointed star shaped mana sparks";

const cards = {
  qianqiu_block: { title: "防御", char: "full", scene: `1girl, solo, she stands on the left, 1.4::${M.axebot} on the right side, separate from her, swinging its axe arm at her::, 1.5::her black ribbons weave together between them into a large black kite shield and the axe strikes the shield::, bright sparks and a shockwave ring at the impact point, she stays calm behind the shield, ${RIB}, ${G}, slate blue and orange background`, negDrop: ["robot"] },
  qianqiu_black_form: { title: "黑化形态", char: "full", scene: `1girl, solo, full body, standing upright in the center, 1.3::from below, low angle looking up::, symmetrical composition, 1.5::huge black ribbons spread out from her back like giant wings::, ribbon tips hardened into blades, 1.4::her eyes glowing red::, her hair lifting in an updraft, 1.3::dark purple and crimson energy aura surging around her::, ${MANA} drawn into her chest, power awakening, overwhelming presence, ${RIB}, ${G}, black and crimson background with a purple vortex` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_skill_test2.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

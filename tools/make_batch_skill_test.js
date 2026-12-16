// 技能 / 能力牌测试：每张都有她，并且一眼看出"她在做什么、作用在谁身上"。生成 build/batch_skill_test.json
// 画法分类：
//   格挡类 —— 黑爪丝带化成盾，挡住一只原版怪物的攻击（有施力方和受力方）
//   看穿类 —— 她看向怪物 / 翻书，紫色准星或眼睛纹样出现在怪物身上
//   法力类 —— 蓝紫色四角星形的法力光点聚向她
//   抽牌 / 预知类 —— 书页、发光卡片在她周围飞动
//   能力牌 —— 她本人的持续状态：光环、变身、长期的标志物，构图更庄重
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";
const MANA = "glowing blue and violet four-pointed star shaped mana sparks";
const BOOK = "a red thread-bound book";

const cards = {
  qianqiu_block: { title: "防御", char: "full", scene: `1girl, solo, ${M.cultist} on the left swings its rusty fishing hook at her, 1.5::her black ribbons weave together in front of her into a large black kite shield and the hook strikes the shield::, sparks and a shockwave ring at the impact, she stays calm behind the shield, ${RIB}, ${G}, slate blue and teal background` },
  qianqiu_observation: { title: "观察", char: "full", scene: `1girl, solo, she holds open ${BOOK} and looks up from it, 1.4::glowing purple crosshair marks and eye symbols appear on ${M.fat_gremlin} and ${M.leaf_slime} in front of her::, thin purple lines of light connect the open book to the marks, the monsters looking nervous, ${RIB}, ${G}, deep purple and gold background` },
  qianqiu_mana_potion: { title: "回蓝药水", char: "full", scene: `1girl, solo, upper body, 1.4::she drinks from a small round glass potion bottle filled with glowing blue liquid::, 1.3::${MANA} swirling up around her body::, a faint blue glow in her eyes, ${RIB} relaxed behind her, ${G}, deep blue and cyan background` },
  qianqiu_leaf_through: { title: "翻阅", char: "full", scene: `1girl, solo, 1.3::she flips rapidly through ${BOOK}, pages fanning out::, 1.4::several glowing translucent cards float up out of the book in a row in front of her, she flicks one card away and it shatters into glitch pixels::, a ribbon curls around her as a shield, ${RIB}, ${G}, amber and violet background` },
  qianqiu_black_form: { title: "黑化形态", char: "full", scene: `1girl, solo, full body, floating, low angle, 1.5::a mass of black ribbons erupts from her back and spirals around her like a storm::, ribbons tipped with blades, her eyes glowing red, 1.3::dark purple and red energy aura, her hair lifting::, ${MANA} drawn into her, power awakening, ${RIB}, ${G}, black and crimson background with a purple vortex` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_skill_test.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

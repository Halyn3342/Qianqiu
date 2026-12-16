// 傀儡、瞬步第三轮：直接描述形状，不用抽象词。生成 build/batch_skills_redo2.json
const fs = require("fs");
const path = require("path");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";

const cards = {
  qianqiu_puppet: { title: "化形·傀儡", char: "full", scene: `1girl, solo, 1.5::a black wooden puppet doll with jointed limbs and a round head, as tall as her, standing beside her and hanging from glowing purple strings::, 1.3::the strings run from her raised fingertips to the doll's arms and head::, the doll raising its arms to guard her, ${RIB}, ${G}, plum and slate background` },
  qianqiu_flash_step: { title: "瞬步", char: "full", scene: `1girl, solo, 1.2::her black pleated skirt::, dashing to the right, 1.5::three semi-transparent copies of her in a row behind her, each one fainter than the last::, 1.2::glitch pixel fragments trailing off the copies::, cards fanned in her hand, speed, ${RIB}, ${G}, cyan and violet background`, negDrop: ["multiple girls"] },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_skills_redo2.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

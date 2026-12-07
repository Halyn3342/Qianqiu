// 反击第四轮：上一轮镜头太近，蛙骑士出画。改成中景、双方都全身入画。生成 build/batch_counter3.json
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";

const cards = {
  qianqiu_counter_strike: { title: "反击", char: "full", scene: `1girl, 1.4::wide shot, two characters facing each other, both full body in frame::, she stands on the right side, 1.5::${M.frog_knight} on the left side, large and clearly visible, lunging toward her with a long golden trident::, 1.4::a black ribbon from her back coils around the trident shaft between them and stops it::, sparks where the ribbon grips the trident, the frog knight wide-eyed and surprised, ${RIB}, ${G}, deep green and magenta background` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_counter3.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

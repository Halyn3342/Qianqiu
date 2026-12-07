// 第三轮：料敌先机、反击、血刃。每张只写一个动作，敌人写大写近。生成 build/batch_monster_redo2.json
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";

const cards = {
  // 只画"先出手"：骑士刚举起连枷，她的丝带已经刺中胸口
  qianqiu_forestall: { title: "料敌先机", char: "full", scene: `1girl, solo, calm expression, ${M.flail_knight} large in the foreground right, 1.5::a single black ribbon from her back stretches straight across the image and its spike tip is buried in the knight's chest plate::, the knight's chest armor cracking with a bright impact burst, the knight caught off guard with the flail still hanging behind it, ${RIB}, ${G}, steel grey and crimson background` },
  // 只画"接住"：丝带缠住三叉戟，蛙骑士大而近
  qianqiu_counter_strike: { title: "反击", char: "full", scene: `1girl, solo, close-up, ${M.frog_knight} large and close in the right half of the image, the frog knight thrusting a long golden trident at her, 1.5::a black ribbon from her back coils tightly around the trident and stops it just before her face::, sparks and a shockwave where the ribbon grips the trident, the frog knight straining and surprised, ${RIB}, ${G}, deep green and magenta background` },
  // 只画"挥砍瞬间"：血刃划开蛤壳
  qianqiu_blood_blade: { title: "血刃", char: "full", scene: `1girl, solo, mid-slash, motion blur, 1.5::a black ribbon from her back hardens into a long blade with a glowing crimson blood edge, swung in a wide arc and cutting into the shell of ${M.sewer_clam}::, 1.2::a bright red crescent slash trail following the blade::, the clam cracking open, blood droplets flying, ${RIB}, ${G}, black and crimson background` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_monster_redo2.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

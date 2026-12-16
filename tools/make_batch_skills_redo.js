// skills_all 里没过的 7 张重做。生成 build/batch_skills_redo.json
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";
const MANA = "glowing blue and violet four-pointed star shaped mana sparks";
const SKIRT = "1.2::her black pleated skirt::"; // 回响、瞬步上一轮裙子变色

const cards = {
  qianqiu_sidestep: { title: "闪身", char: "full", scene: `1girl, solo, she leans back to the left, 1.5::${M.scroll_of_biting} large and close, lunging past her with its fangs snapping shut on empty air::, her eyes calm, ${MANA} gathering in her open palm, ${RIB}, ${G}, purple and teal background` },
  qianqiu_shelter: { title: "庇护", char: "full", scene: `1girl, solo, upper body, 1.5::her black ribbons wrap around her into a round cocoon, the cocoon half open at the front showing her inside::, she rests inside with eyes closed and hugs her knees, warm golden light glowing inside the cocoon, small wounds on her arm closing, ${RIB}, ${G}, dark purple and warm amber background` },
  qianqiu_assimilation: { title: "同化", char: "full", scene: `1girl, solo, ${M.chomper} in front of her, 1.5::her black ribbons wrap around the golden shell and copy it, golden shell plates forming on her ribbons::, glowing purple lines connecting the shell and her ribbons, ${RIB}, ${G}, gold and violet background` },
  qianqiu_solidify: { title: "化实", char: "full", scene: `1girl, solo, upper body, 1.5::she holds up a card in her palm, one half of the card ghostly translucent and the other half solid black with ribbon patterns::, 1.3::a bright line of light cracks across the card where it turns solid::, translucent fragments condensing into it, ${RIB}, ${G}, grey and violet background` },
  qianqiu_puppet: { title: "化形·傀儡", char: "full", scene: `1girl, solo, 1.5::a tall black faceless marionette puppet made of woven black ribbons, as tall as her, stands guard in front of her::, 1.3::she controls it with glowing purple strings from her fingertips::, the puppet holding a black blade, ${RIB}, ${G}, plum and slate background` },
  qianqiu_echo: { title: "回响", char: "full", scene: `1girl, solo, ${SKIRT}, 1.4::she claps her hands and rings of echo ripples spread outward through the air::, glowing heart shapes growing larger in each ripple, ${RIB}, ${G}, violet and teal background` },
  qianqiu_flash_step: { title: "瞬步", char: "full", scene: `1girl, solo, ${SKIRT}, dashing forward, 1.5::a trail of three fading purple glitch afterimages of her behind her::, glitch pixel fragments, cards fanned in her hand, speed, ${RIB}, ${G}, cyan and violet background` },
};
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_skills_redo.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

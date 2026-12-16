// 技能 / 能力牌全量重做。规则见 make_batch_skill_test.js 顶部注释。生成 build/batch_skills_all.json
// 已定稿不重出：黑化形态（skill_test2 #2）、观察、回蓝药水（skill_test #1）、读取（v3_test #1）。
// 回溯、启示录是先古卡，要竖版 832x1216，单独处理。
// 互动对象只用非人形怪物（人形怪的服装会串到她身上，见防御第一次测试）。
const fs = require("fs");
const path = require("path");
const M = require("./monsters.js");
const base = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"), "utf8"));
const names = JSON.parse(fs.readFileSync(path.join(__dirname, "card_art_names.json"), "utf8"));
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const G = "red and purple glitch effect, chromatic aberration";
const MANA = "glowing blue and violet four-pointed star shaped mana sparks";
const BOOK = "a red thread-bound book";
const MARK = "glowing purple crosshair marks and eye symbols";
const CARDS = "glowing translucent playing cards with black ribbon patterns";
const SHIELD = (m, act) => `1girl, solo, she stands on the left, 1.4::${m} on the right side, separate from her, ${act}::`;

// 中文卡名 -> 场景
const S = {
  // ---------- 格挡 / 防御 ----------
  "防御": `${SHIELD(M.axebot, "swinging its axe arm at her")}, 1.5::her black ribbons weave together between them into a large black kite shield and the axe strikes the shield::, bright sparks and a shockwave ring, she stays calm behind the shield, ${RIB}, ${G}, slate blue and orange background`,
  "盾化": `${SHIELD(M.two_tailed_rat, "leaping to bite her")}, 1.5::a black ribbon hardens into a round black buckler on her forearm and the rat bites the buckler::, sparks, ${RIB}, ${G}, warm brown and violet background`,
  "化形·大盾": `${SHIELD(M.mawler, "slamming its long neck down at her")}, 1.5::her ribbons form a huge black tower shield taller than her, she braces behind it with both hands::, the impact cracking the ground, shockwave, ${RIB}, ${G}, teal and dark violet background`,
  "黑盾": `${SHIELD(M.toadpole, "spitting a stream of water at her")}, 1.5::several small black hexagonal shield plates made of ribbon float in layers in front of her and block the spray::, splashes, ${RIB}, ${G}, deep blue and violet background`,
  "预判打击": `${SHIELD(M.nibbit, "lunging with its big jaw open")}, 1.4::a ribbon shield already in place blocks the bite::, 1.2::behind her another ribbon coils back with a sharp spike, ready to strike next::, ${RIB}, ${G}, green and plum background`,
  "反击姿态": `1girl, solo, low crouching battle stance, 1.5::her ribbons form a spiky black shell around her like a hedgehog::, ${M.spiny_toad} bites the shell and recoils with a spike in its lip, comical, ${RIB}, ${G}, olive and crimson background`,
  "闪避": `1girl, solo, 1.4::she sidesteps gracefully as ${M.axebot} swings its axe and misses, the axe cutting only her purple afterimage::, ${CARDS} flipping into her hand, ${RIB}, ${G}, orange and navy background`,
  "闪身": `1girl, solo, 1.4::she leans back and ${M.scroll_of_biting} lunges past her, biting empty air::, her eyes calm and half-closed, ${MANA} gathering in her palm, ${RIB}, ${G}, purple and teal background`,
  "静水": `1girl, solo, she stands calmly on a perfectly still water surface with a clear reflection, eyes closed, 1.4::her ribbons curve around her into a smooth black dome shield::, ${MANA} floating motionless around her, serene, ${RIB}, ${G}, pale blue and indigo background`,
  "深度思考": `1girl, solo, 1.3::she floats cross-legged in the air, eyes closed, deep in thought::, ${BOOK} floating open in front of her, translucent purple diagrams and gears turning around her head, ribbons wrapped loosely around her as a shell, ${RIB}, ${G}, deep indigo and gold background`,
  "庇护": `1girl, solo, 1.5::her black ribbons wrap around her into a closed cocoon shelter with a warm golden glow inside::, she rests inside curled up, eyes closed, small wounds on her arm closing, ${RIB}, ${G}, dark purple and warm amber background`,
  "回流": `1girl, solo, 1.4::${MANA} flow backward in a spiral around her and form a translucent blue barrier::, her hand raised, a clock-like spiral, ${RIB}, ${G}, deep blue and teal background`,
  "贪心": `1girl, solo, 1.4::she pulls card after card from a glowing deck, a tall stack of ${CARDS} piling up in her arms::, slightly greedy smug expression, a ribbon curled as a shield, ${RIB}, ${G}, gold and violet background`,
  "护佑护符": `1girl, solo, upper body, 1.4::she holds up a glowing jade amulet on a red cord::, a soft green protective barrier around her, a small scratch on her cheek healing with green light, ${RIB}, ${G}, jade green and dark purple background`,
  "同化": `1girl, solo, ${M.living_shield} in front of her, 1.4::her ribbons latch onto its bark armor and copy it, black bark-like plates forming on her ribbons::, glowing purple lines connecting them, ${RIB}, ${G}, emerald and violet background`,
  "认知屏障": `1girl, solo, 1.4::a wall of floating ${MARK} forms between her and a group of ${M.fogmog}, three of them::, the marks stick onto the blobs, a purple barrier shimmering, ${BOOK} open in her hand, ${RIB}, ${G}, olive and purple background`,
  "通晓": `1girl, solo, ${BOOK} glowing in her hand, 1.4::${MARK} peel off ${M.chomper} and fly back to her, forming a glowing purple shield around her::, ${RIB}, ${G}, gold and purple background`,

  // ---------- 看穿 / 识破 ----------
  "识破": `1girl, solo, 1.4::she points at ${M.spiny_toad} and a glowing purple crosshair locks onto it::, the toad startled, sweating, ${RIB}, ${G}, green and violet background`,
  "法力凝视": `1girl, solo, close-up, 1.4::her eyes glow bright blue, ${MANA} orbiting her::, 1.3::a beam from her gaze covers ${M.chomper} with many ${MARK}::, ${RIB}, ${G}, deep blue and gold background`,
  "批发剧透": `1girl, solo, 1.4::she flings open pages from ${BOOK} like a fan of cards toward ${M.bowlbug}::, each page sticking to a bug and leaving a purple eye mark, the bugs panicking, ${RIB}, ${G}, orange and purple background`,
  "协查任务": `1girl, solo, 1.4::a floating investigation board in front of her with sketches of monsters pinned up and red strings connecting them::, she pins a new note, ${CARDS} in her other hand, ${RIB}, ${G}, dark wood brown and crimson background`,
  "感知": `1girl, solo, 1.3::her eyes glow, she senses ${M.thieving_hopper}'s next move::, 1.3::a translucent purple ghost image of the hopper's planned leap shown ahead of it::, a ribbon shield raised at the predicted spot, ${RIB}, ${G}, teal and violet background`,
  "洞悉弱点": `1girl, solo, power aura, 1.4::a glowing purple crosshair lens in front of her eye::, 1.3::the weak points of ${M.chomper} highlighted with glowing red cracks::, cold expression, ${RIB}, ${G}, black and purple background`,
  "攻略书": `1girl, solo, 1.4::she holds a thick game strategy guidebook with many colored tabs::, translucent diagrams of ${M.byrdpip} and ${M.bowlbug} with arrows and purple marks floating around her, confident, ${RIB}, ${G}, gold and indigo background`,
  "已知结局": `1girl, solo, 1.4::she opens ${BOOK} to its glowing last page::, burning cards drifting away from her and turning into purple eye marks flying off, calm knowing smile, ${RIB}, ${G}, crimson and gold background`,
  "翻阅": `1girl, solo, 1.3::she flips rapidly through ${BOOK}, pages fanning out::, 1.4::several glowing translucent cards float up out of the book in a row in front of her, she flicks one card away and it shatters into glitch pixels::, a ribbon curls around her as a shield, ${RIB}, ${G}, amber and violet background`,
  "剧透": `1girl, solo, 1.4::she peeks at the end of ${BOOK} with a smug little smile::, 1.2::small glowing scenes of the future floating out as ${CARDS}::, ${RIB}, ${G}, violet and amber background`,

  // ---------- 法力 ----------
  "源泉": `1girl, solo, 1.4::she stands in a glowing pool of mana from which ${MANA} rise endlessly::, dawn light, peaceful, ${RIB}, ${G}, sky blue and violet background`,
  "源流": `1girl, solo, 1.5::a fountain of ${MANA} erupts behind her::, she raises one hand, a glowing crystal vessel above her filling up and growing larger, ${RIB}, ${G}, deep blue and cyan background`,
  "法力潮汐": `1girl, solo, she stands on dark water under a huge full moon, 1.5::glowing blue mana tide waves rising around her::, ${MANA}, her ribbons forming a barrier from the waves, ${RIB}, ${G}, navy and silver background`,
  "相位转换": `1girl, solo, 1.5::half her body shifts phase, dissolving into blue glitch pixels and ${MANA}::, the other half solid, ${RIB}, ${G}, cyan and violet background`,
  "法力共鸣": `1girl, solo, 1.4::she stands in a glowing ritual circle on the floor, two cards burning in the circle::, ${MANA} and red energy rising into her, ${RIB}, ${G}, purple and crimson background`,
  "献祭": `1girl, solo, 1.4::a ribbon blade cuts her palm and her blood drops turn into ${MANA} and glowing cards::, determined expression, ${RIB}, ${G}, black and crimson background`,
  "虚实转换": `1girl, solo, 1.4::a card in her hand flickers between translucent illusion and solid black ribbon card::, half of her outline translucent, ${MANA}, ${RIB}, ${G}, silver and violet background`,

  // ---------- 黑爪 / 化形 ----------
  "黑爪印记": `1girl, solo, upper body, 1.4::a glowing black claw-shaped sigil burns onto the back of her hand::, ribbons from her back curling toward the sigil, ${RIB}, ${G}, black and crimson background`,
  "深化": `1girl, solo, 1.4::her black ribbons thicken and grow black armored plates, the sigil on her back glowing deeper red::, determined, ${RIB}, ${G}, dark red and black background`,
  "化形术": `1girl, solo, 1.4::she holds up a glowing card that unravels into black ribbons and reshapes into a black weapon::, small floating weapon silhouettes made of ribbon, sword, spear, shield, ${RIB}, ${G}, violet and slate background`,
  "化实": `1girl, solo, 1.4::a translucent ghostly card in her palm solidifies into a solid black ribbon card::, cracks of light, ${RIB}, ${G}, grey and violet background`,
  "暴雨": `1girl, solo, 1.4::she throws her cards up into the air and a storm of black ribbon cards rains down around her::, dark storm clouds, ${RIB}, ${G}, dark grey and purple background`,
  "千变万化": `1girl, solo, 1.4::dozens of cards swirl around her in a vortex and each one turns into a black ribbon card::, ${RIB}, ${G}, deep purple and silver background`,
  "早有准备": `1girl, solo, standing with arms crossed, calm confident smile, 1.4::three black ribbon weapons hover ready around her, a spear, a blade and a shield::, ${CARDS} fanned out behind her, ${MANA}, ${RIB}, ${G}, teal and gold background`,
  "定义": `1girl, solo, 1.4::she writes in ${BOOK} with a glowing quill and the written lines become black ribbons that wrap around floating cards::, ${RIB}, ${G}, parchment gold and violet background`,
  "精通": `1girl, solo, calm expert pose, 1.4::many black ribbon weapon forms orbit around her, sword, axe, spear, crossbow, shield::, each card turning into black and giving off sparks, ${RIB}, ${G}, indigo and gold background`,
  "连招": `1girl, solo, dynamic pose, 1.4::a chain of black ribbon spikes strikes forward one after another, and glowing cards flip out of the air after each strike::, ${RIB}, ${G}, orange and violet background`,
  "化形·傀儡": `1girl, solo, 1.5::her ribbons form a tall black puppet doll figure beside her that stands guard::, she holds glowing threads attached to it, ${RIB}, ${G}, plum and slate background`,
  "泥淖之躯": `1girl, solo, she stands knee-deep in a black glossy swamp, 1.4::discarded black ribbons melt into the mire and harden into dark armor plates on her legs::, bubbles, ${RIB}, ${G}, dark olive and purple background`,
  "崩坏": `1girl, solo, she watches calmly, 1.4::${M.living_shield} in front of her cracking apart into red glitch pixels where her ribbon spike pierced it::, the cracks spreading like corrupted data, ${RIB}, ${G}, black and red background`,

  // ---------- 强化 / 回复 ----------
  "赋能": `1girl, solo, 1.4::she clenches her fist and her ribbons surge with red energy, ribbon tips glowing bright red::, ${RIB}, ${G}, crimson and black background`,
  "顿悟": `1girl, solo, 1.4::a beam of light falls on her from above, eyes wide with sudden realization::, ${BOOK} glowing, purple shards turning into shield fragments around her, ${RIB}, ${G}, gold and violet background`,
  "强化药剂": `1girl, solo, upper body, 1.4::she drinks a glowing red and green potion::, red and green aura surging, her ribbons growing thicker, ${RIB}, ${G}, crimson and emerald background`,
  "经验药水": `1girl, solo, upper body, 1.4::she holds up a glowing golden potion bottle::, golden sparkles and small glowing heart shapes rising, ${RIB}, ${G}, gold and teal background`,
  "投掷药剂": `1girl, solo, 1.4::she throws a green healing potion bottle in a high arc::, the bottle glowing, green sparkles trailing, ${RIB}, ${G}, green and sky blue background`,
  "绽放": `1girl, solo, 1.4::giant translucent glowing flower petals bloom around her and wrap her in a shimmering layer::, ${RIB}, ${G}, pink and violet background`,
  "脉动": `1girl, solo, 1.4::a glowing red heartbeat pulse ring expands from her chest::, warm red light, small wounds healing, ${RIB}, ${G}, dark red and rose background`,
  "坚韧体魄": `1girl, solo, firm stance, 1.4::her ribbons harden into black scale plates covering her arms and shoulders::, ${RIB}, ${G}, iron grey and crimson background`,
  "玉竹笛": `1girl, solo, 1.5::she plays a jade green bamboo flute::, green musical notes and leaves flowing around, soft healing light, ${RIB}, ${G}, jade green and lavender background`,
  "月光": `1girl, solo, 1.4::she stands under a huge moon bathed in a beam of silver moonlight, looking up::, silver glow, ${RIB}, ${G}, midnight blue and silver background`,
  "回响": `1girl, solo, 1.4::she claps her hands and rings of echo ripples spread outward::, glowing heart shapes growing in the ripples, ${RIB}, ${G}, violet and teal background`,
  "共振": `1girl, solo, 1.4::a purple resonance wave spreads from her and hits ${M.spiny_toad}::, her aura growing while the toad shrinks and its spikes droop, ${RIB}, ${G}, purple and green background`,
  "契约": `1girl, solo, 1.4::a glowing red contract scroll floats between her and ${M.sewer_clam}, a red chain linking her hand to the clam::, red threads of life flowing from the clam toward her, ${RIB}, ${G}, crimson and dark purple background`,
  "镜像": `1girl, solo, 1.4::she stands before a floating mirror shard, her reflection hands a copy of a glowing card out through the mirror to her::, ${RIB}, ${G}, silver and violet background`,
  "瞬步": `1girl, solo, 1.4::she blinks forward leaving a glitch pixel afterimage behind::, cards fanned in her hand, speed, ${RIB}, ${G}, cyan and violet background`,
  "游戏结束！": `1girl, solo, epic, 1.4::a giant shattering red glitch screen behind her::, 1.3::${M.cultist}, ${M.fat_gremlin} and ${M.leaf_slime} frozen and turned grey in the background::, her aura blazing gold and purple, her ribbons spread wide, ${RIB}, ${G}, black and red background`,
};

const cards = {};
for (const [t, scene] of Object.entries(S)) {
  const f = names[t];
  if (!f) throw new Error("no card file for " + t);
  cards[f.replace(/\.png$/, "")] = { title: t, char: "full", scene };
}
cards.qianqiu_block.negDrop = ["robot"]; cards.qianqiu_dodge.negDrop = ["robot"];
fs.writeFileSync(path.join(__dirname, "..", "build", "batch_skills_all.json"), JSON.stringify({ opts: base.opts, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

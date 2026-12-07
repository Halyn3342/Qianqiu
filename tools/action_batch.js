// 动作版批量：为一组卡新建工作台标签页（两张精确参考：原版风格 + 角色设定稿），各生成 N 张。
// 规则见 ArtDocs/卡图提示词.md 的"动作版"一节。
// 用法：node action_batch.js setup <批次名>        建草稿（不生成），写入 build/action_<批次名>.json
//       node action_batch.js start <批次名> [张数]  每张卡生成 N 张（默认 1）
//       node action_batch.js status <批次名>        查询并把结果复制到 E:\Qianqiu\卡图\候选\<批次名>
const fs = require("fs");
const path = require("path");
const { call, must } = require("./nai.js");

const STYLE_REF = "E:\\Qianqiu\\风格参考\\blade_dance.png";
const DESIGN_REF = "E:\\Qianqiu\\风格参考\\设定稿_IMG_4052.png";
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, impact effect, motion smear, dynamic angle, foreshortening, perspective";
const NEG = "nsfw, lowres, text, watermark, signature, logo, lineart, black outlines, thick outlines, ink, manga, speed lines, cluttered, abstract, 3d, photorealistic, painterly, sketch, texture, noise, blurry, mecha, robot, armor, monochrome, desaturated, multiple girls, extra arms, bad hands, very long hair, absurdly long hair, wooden shield, metal shield, held weapon, holding weapon, holding shield, holding spear";
const NEG_HAND = ", face, eyes, head, hair, full body, upper body, extra fingers, claws, fingernails, long nails, claws on fingers, claw gloves";
const NEG_NONE = ", 1girl, person, humanoid, hand, face";
const CHAR_FULL = "1.2::late teens::, slender, normal proportions, pale skin, 1.4::waist-length hair::, straight hair, light purple hair, lavender hair, blunt bangs, sidelocks reaching chest, light purple eyes, sleepy eyes, eye highlights, calm, neutral expression, black inner dress, single white cloth panel covering only the front of torso, no buttons, wide white sleeves, sleeves past fingers, light blue-purple sleeve lining, black collar, orange braided cord tied around collarbone, tassels hanging, black pleated short skirt";
const CHAR_HAND = "pale skin, slender hand, wide white sleeve, sleeve past wrist, light blue-purple sleeve lining";
const RIB = "glossy black ribbons 1.3::growing out of her back::";
const GLITCH = "red and purple glitch effect on the edges, chromatic aberration";

// 2026-12-05 细节与变化：细节包、黑爪材质、去掉 cluttered（见 卡图提示词.md）
const DETAIL = "highly detailed, intricate details, floating particles, embers, glitch pixel fragments, small debris, layered depth, foreground and background elements, multiple light sources, secondary rim light in a contrasting color";
const RIB2 = "black ribbons with an iridescent purple sheen, faint glowing red cracks inside, liquid ooze surface, layered highlights";
const NEG2 = NEG.replace("cluttered", "messy composition");

// char: full = 露人（角色提示词完整外观）；hand = 只露手；none = 不露人（不加设定稿参考）
const BATCHES = {
  starter_and_claws: {
    qianqiu_read: { title: "读取", char: "full", scene: `1girl, solo, upper body, low angle, she holds open a red thread-bound book, 1.2::glowing purple runes stream out of the pages into her eyes::, her eyes glowing faintly, ${RIB} rising behind her, the ribbons charged with surging red and purple energy, power up aura, ${GLITCH}, deep violet and indigo background` },
    qianqiu_retrace: { title: "回溯", char: "full", scene: `1girl, solo, upper body, 1.2::time rewinding::, book pages flying backward into the red thread-bound book in her hands, a huge shattered clock face behind her with hands spinning backward, ${RIB} coiling backward in spirals, afterimages of her in reverse, ${GLITCH}, deep indigo and gold background` },
    qianqiu_transformation: { title: "变化", char: "hand", scene: `close-up, 1.2::head out of frame::, a pale hand from a wide white sleeve holding up a single playing card, 1.3::black ribbons from behind wrap around the card and reshape it::, half of the card already turned into a sharp black spike pointing at the viewer, glitch pixels peeling off the card, ${GLITCH}, violet and teal background` },
    qianqiu_stab: { title: "刺击", char: "none", scene: `no humans, 1.3::a single glossy black ribbon hardened into a sharp spike::, 1.2::stabbing straight toward the viewer::, extreme foreshortening, the spike tip in the very front of the frame, the ribbon trailing back out of frame, thick motion smear, air shockwave ring around the tip, ${GLITCH}, crimson and dark red background` },
    qianqiu_shield: { title: "盾化", char: "none", scene: `no humans, 1.3::a small round shield woven from glossy black ribbons::, in the foreground, an incoming arrow shattering against the shield, bright sparks at the impact point, ribbons trailing back out of frame, ${GLITCH}, teal and dark blue background` },
    qianqiu_crossbow: { title: "化形·弩箭", char: "full", scene: `1girl, solo, small in the background, ${RIB}, 1.3::the ribbons stretched taut into a giant crossbow shape::, 1.2::a black bolt fired toward the viewer::, the bolt tip in the foreground, foreshortening, recoil shockwave, ${GLITCH}, teal and navy background` },
    qianqiu_lance: { title: "化形·火枪", char: "hand", scene: `close-up, 1.2::head out of frame::, her arm in a wide white sleeve extended toward the viewer, hand pointing with index finger, 1.3::a black ribbon from behind coils along her arm into a long gun barrel::, 1.2::muzzle flash and a bullet fired toward the viewer::, foreshortening, smoke rings, ${GLITCH}, dark orange and maroon background` },
    qianqiu_one_hand: { title: "化形·片手", char: "full", scene: `1girl, solo, upper body, ${RIB}, 1.3::one ribbon hardened into a short black sword slashing toward the viewer::, another ribbon hardened into a small black buckler guarding her, slash arc in the foreground, ${GLITCH}, slate blue and violet background` },
    qianqiu_axe: { title: "化形·斩斧", char: "full", scene: `1girl, solo, small in the background, 1.2::low angle, looking up::, ${RIB}, 1.3::the ribbons merged into a huge black axe head::, 1.2::the axe chopping down from above toward the viewer::, the axe blade dominates the frame, black ooze dripping, impact shockwave, ${GLITCH}, maroon and orange background` },
    qianqiu_greatsword: { title: "化形·大剑", char: "full", scene: `1girl, solo, small in the background, ${RIB}, 1.3::the ribbons merged into an enormous black greatsword::, 1.2::the greatsword sweeping horizontally across the whole frame::, wide arc motion smear, several dark enemy silhouettes knocked away, ${GLITCH}, deep violet and crimson background` },
    qianqiu_whip: { title: "化形·鞭子", char: "full", scene: `1girl, solo, 1.2::from above::, ${RIB}, 1.3::several long ribbons lashing like whips in a spiral around her::, whip cracks bursting with sparks, multiple arcs, ${GLITCH}, purple and pink background` },
    qianqiu_big_shield: { title: "化形·大盾", char: "full", scene: `1girl, solo, front view, ${RIB}, 1.3::the ribbons woven into a towering black tower shield planted in the ground in front of her::, the shield much taller than her, she peeks out from behind it, enemy attacks crashing against the shield face, bright sparks and cracks, ${GLITCH}, cobalt blue and navy background` },
    qianqiu_puppet: { title: "化形·傀儡", char: "hand", scene: `1.2::head out of frame::, her hand in a wide white sleeve raised at the top of the frame, 1.3::black ribbons hang from her fingers like puppet strings::, controlling a faceless black marionette woven from ribbons, 1.2::the marionette leaping toward the viewer::, foreshortening, ${GLITCH}, indigo and grey violet background` },
  },
  detail_test: {
    qianqiu_sever: { title: "斩断", char: "full", scene: `1girl, solo, she is small in the background, 1.2::backlighting, silhouette, rim light::, her robe partially out of frame, ${RIB2} growing out of her back, 1.3::one ribbon hardened into a huge black blade cleaving diagonally across the frame::, the blade dominates the foreground, cracked stone floor of a tower, broken stone chunks and sparks flying, bright white cut line, ${GLITCH}, burnt orange and gold background` },
    qianqiu_multi_stab: { title: "多重刺击", char: "none", scene: `no humans, 1.2::pov, attacking viewer, incoming attack::, ${RIB2}, 1.3::three thin ribbon spikes stabbing toward the viewer one after another::, afterimages of the previous stabs still fading, the nearest spike tip in the very front, foreshortening, shattered glass fragments flying toward the viewer, ${GLITCH}, teal and deep blue background` },
    qianqiu_echo_slash: { title: "回响斩", char: "full", scene: `1girl, solo, 1.2::from behind, over-the-shoulder shot::, looking past her at a dark enemy silhouette, her robe partially out of frame, ${RIB2} growing out of her back, 1.3::a ribbon blade slashing toward the enemy::, two translucent echo afterimages of the slash trailing behind it, chains and torn banners in the background, ${GLITCH}, crimson and dark red background` },
  },
  // 第二批：普通攻击牌（斩断已在 detail_test 定稿）。镜头、配色轮换；越肩只露肩发；不露人的多段攻击写具体。
  batch2_attacks: {
    qianqiu_echo_slash: { title: "回响斩", char: "full", scene: `1girl, solo, 1.2::from behind, over-the-shoulder shot::, 1.3::only her shoulder and hair visible at the left edge of the frame::, ${RIB2} growing out of her back, 1.3::a huge ribbon blade slashing toward a dark enemy silhouette::, the blade dominates the frame, 1.2::two translucent echo afterimages of the same slash trailing behind it::, chains and torn banners in the background, ${GLITCH}, crimson and dark red background` },
    qianqiu_mana_drain: { title: "法力汲取", char: "hand", scene: `1.2::hand focus, head out of frame::, her open palm in a wide white sleeve at the lower right, ${RIB2} from behind her, 1.3::a ribbon blade pierces a dark enemy silhouette::, 1.2::glowing lavender star particles flow back along the ribbon into her palm::, ${GLITCH}, deep blue and cyan background` },
    qianqiu_multi_stab: { title: "多重刺击", char: "none", scene: `no humans, 1.2::pov, attacking viewer, incoming attack::, ${RIB2}, 1.4::three separate long black spikes side by side::, staggered at different depths, 1.2::each spike clearly separate::, all three stabbing straight toward the viewer, foreshortening, the nearest spike tip in the very front, shattered glass fragments flying toward the viewer, ${GLITCH}, teal and deep teal background` },
    qianqiu_life_cycle: { title: "生命回转", char: "full", scene: `1girl, solo, she is small in the background, ${RIB2} growing out of her back, 1.3::a ribbon blade slashing through a dark enemy silhouette in the foreground::, 1.2::thin glowing red threads of life flowing from the wound back to her::, red spider lily petals swirling, ${GLITCH}, dark teal and rose background` },
    qianqiu_blood_blade: { title: "血刃", char: "hand", scene: `1.2::hand focus, head out of frame::, her wrist in a wide white sleeve with a fresh cut, 1.3::dripping blood twisting together with a black ribbon into a long crimson blade::, the blood blade slashing outward in a wide arc, blood droplets flying, ${GLITCH}, maroon and black background` },
    qianqiu_gaze: { title: "注视", char: "full", scene: `1girl, solo, 1.3::extreme close-up of her half-closed glowing purple eye in the foreground::, 1.2::a row of dark enemy silhouettes reflected in her pupil::, in the background ${RIB2} sweeping across the same row of enemies, purple crosshair marks appearing on each enemy, ${GLITCH}, indigo and cyan background` },
    qianqiu_sensitive_strike: { title: "敏感打击", char: "none", scene: `no humans, 1.2::pov from the enemy::, a dark enemy arm raising a jagged weapon in the foreground, 1.3::a black ribbon spike strikes the enemy's wrist first::, a glowing purple crosshair mark on the wrist, the weapon slipping from its grip, ${RIB2}, ${GLITCH}, gold and dark teal background` },
    qianqiu_shadow_strike: { title: "影击", char: "full", scene: `1girl, solo, she is small in the background, 1.2::backlighting, silhouette, rim light::, ${RIB2} growing out of her back, 1.3::a ribbon blade striking down together with its own dark shadow copy::, 1.2::the blade and its shadow hitting at the same moment::, double impact, ${GLITCH}, slate grey and amber background` },
    qianqiu_full_moon: { title: "盈月", char: "full", scene: `1girl, solo, 1.2::small silhouette of her in front of a giant full moon::, ${RIB2} growing out of her back, 1.3::a huge crescent-moon-shaped ribbon blade sweeping across a row of dark enemy silhouettes::, moonlight rim light, night clouds, ${GLITCH}, night blue and pale gold background` },
  },
  // 第三批：罕见攻击牌（9 张化形黑爪牌已在 starter_and_claws 完成）。
  batch3_attacks: {
    qianqiu_glint: { title: "灵光", char: "none", scene: `no humans, extreme close-up of the weapon, ${RIB2}, 1.3::the tip of a ribbon blade flashing with a brilliant four-pointed star glint::, 1.2::many tiny star sparks gathering into the glint::, lens flare, ${GLITCH}, navy blue and silver cyan background` },
    qianqiu_combo_strike: { title: "连击", char: "full", scene: `1girl, solo, 1.2::from behind, over-the-shoulder shot::, 1.3::only her shoulder and hair visible at the right edge of the frame::, ${RIB2} growing out of her back, 1.3::two ribbon blades slashing in an X across a dark enemy silhouette::, two bright crossing slash arcs, sparks at the crossing point, ${GLITCH}, deep orange and violet background` },
    qianqiu_combust: { title: "爆裂", char: "full", scene: `1girl, solo, she is small in the background, ${RIB2} growing out of her back, 1.3::lavender star energy compressed at the tip of a ribbon then exploding::, 1.2::the explosion fills the foreground::, star-shaped shards and shockwave rings, ${GLITCH}, dark navy and hot pink background` },
    qianqiu_counter_strike: { title: "反击", char: "none", scene: `no humans, 1.2::pov, attacking viewer::, a dark enemy blade shattering against a black ribbon guard in the foreground, 1.3::the ribbon twisting into a spike and stabbing back toward the viewer::, sparks and metal shards, foreshortening, ${RIB2}, ${GLITCH}, steel blue and orange background` },
    qianqiu_blood_strike: { title: "血袭", char: "hand", scene: `1.2::hand focus, head out of frame::, her hand in a wide white sleeve slowly closing into a fist, ${RIB2} from behind her, 1.2::a ribbon blade pierces a dark enemy silhouette::, 1.3::red blood mist drawn out of the enemy flowing back along the ribbon to her::, red spider lily petals, ${GLITCH}, deep plum and scarlet background` },
    qianqiu_cognition_harvest: { title: "认知收割", char: "full", scene: `1girl, solo, she is small in the background, 1.2::backlighting, silhouette, rim light::, ${RIB2} growing out of her back, 1.3::a huge sickle-shaped ribbon blade reaping through a row of glowing purple crosshair marks on a dark enemy silhouette::, the crosshairs shattering, ${GLITCH}, indigo and lime green background` },
    qianqiu_siphon: { title: "吸取", char: "none", scene: `no humans, extreme close-up, ${RIB2}, 1.3::three thin ribbon needles piercing a dark enemy silhouette::, 1.2::glowing lavender star particles flowing backward along the ribbons::, ${GLITCH}, teal and lavender background` },
    qianqiu_surprise_strike: { title: "突袭", char: "none", scene: `no humans, low angle, a dark enemy silhouette standing over its own long shadow, 1.3::a black ribbon spike bursting out of the enemy's shadow on the ground::, surprise attack, splashing black ooze, ${RIB2}, ${GLITCH}, dark green and gold background` },
    qianqiu_thrust: { title: "突刺", char: "none", scene: `no humans, extreme close-up, ${RIB2}, 1.3::a thin rapier-like ribbon blade piercing straight through a line of floating glowing status icons::, 1.2::each icon shattering in turn::, foreshortening, ${GLITCH}, cyan and magenta background` },
    qianqiu_blood_fury: { title: "血怒斩", char: "full", scene: `1girl, solo, upper body, 1.2::low angle::, her eyes glowing red, a few blood stains on her white robe, ${RIB2} growing out of her back, 1.3::the ribbons merged into a huge jagged black blade::, 1.2::two slash arcs at once, double slash::, ${GLITCH}, black and blood red background` },
    qianqiu_break_limit: { title: "破限", char: "full", scene: `1girl, solo, she is small in the background, ${RIB2} growing out of her back, 1.3::a ribbon blade smashing a huge glowing health bar gauge in the foreground::, the gauge shattering into glass shards, overflow light bursting out, ${GLITCH}, gold and dark brown background` },
    qianqiu_forestall: { title: "料敌先机", char: "none", scene: `no humans, a dark enemy silhouette winding up a heavy attack, a glowing red exclamation mark intent icon above its head, 1.3::a black ribbon spike already pressed against its throat::, frozen moment, time stop, ${RIB2}, ${GLITCH}, dusk orange and slate blue background` },
  },
  // 第四批：稀有攻击牌。稀有卡更有气势，允许她多出镜。
  batch4_attacks: {
    qianqiu_thousand_strike: { title: "千段击", char: "full", scene: `1girl, solo, 1.3::from above, aerial view::, she is tiny at the center of the frame, ${RIB2} growing out of her back, 1.3::hundreds of ribbon spikes radiating out from her and raining down on the enemy silhouettes all around::, glowing star particles, radial composition, ${GLITCH}, deep violet and gold background` },
    qianqiu_blood_falls: { title: "血瀑", char: "none", scene: `no humans, 1.3::a waterfall of blood pouring down from above::, 1.2::three ribbon blades hidden inside the blood stream crashing down one after another onto a dark enemy silhouette::, blood splashes and droplets, ${RIB2}, ${GLITCH}, black and crimson background` },
    qianqiu_finality: { title: "终焉", char: "full", scene: `1girl, solo, she is small in the background, 1.2::backlighting, silhouette, rim light::, a single drop of blood falling from her fingertip, ${RIB2} growing out of her back, 1.3::a gigantic ribbon blade falling like a guillotine onto a dark enemy silhouette::, cracked sky, dramatic, ${GLITCH}, blood red and black background` },
    qianqiu_judgment: { title: "审判", char: "none", scene: `no humans, 1.2::low angle, looking up::, a pillar of light from the sky, 1.3::a gigantic ribbon blade descending from the heavens inside the light pillar::, a dark enemy silhouette kneeling below, glowing energy orbs bursting out, divine judgment, ${RIB2}, ${GLITCH}, white gold and indigo background` },
    qianqiu_fate_guide: { title: "天命攻略", char: "full", scene: `1girl, solo, upper body, dynamic angle, her long hair flowing, 1.3::she holds open a red thread-bound book::, 1.2::red arrows and red spears floating around her::, loose book pages flying out and turning into red spears shooting forward, ${RIB2} growing out of her back, glitch noise, white background with faint grid lines, red and black accents` },
    qianqiu_mire_claw: { title: "泥淖之爪", char: "none", scene: `no humans, 1.2::low angle::, 1.3::a gigantic black claw rising out of a pool of black mire::, black ooze dripping, 1.2::fragments of playing cards dissolving and being sucked into the mire::, ${RIB2}, ${GLITCH}, dark teal and violet background` },
  },
};

const BATCH_OPTS = {
  batch4_attacks: { style: STYLE + ", " + DETAIL, neg: NEG2 },
  detail_test: { style: STYLE + ", " + DETAIL, neg: NEG2 },
  batch2_attacks: { style: STYLE + ", " + DETAIL, neg: NEG2 },
  batch3_attacks: { style: STYLE + ", " + DETAIL, neg: NEG2 },
};

const [mode, batchName, countArg] = process.argv.slice(2);
// 批次可以写在上面的 BATCHES 里，也可以放在 build/batch_<名>.json：{ "opts": {style, neg}, "cards": {id: {title, char, scene}} }
const batchFile = path.join(__dirname, "..", "build", `batch_${batchName}.json`);
const fileBatch = fs.existsSync(batchFile) ? JSON.parse(fs.readFileSync(batchFile, "utf8")) : null;
const batch = BATCHES[batchName] || fileBatch?.cards;
const OPTS = BATCH_OPTS[batchName] || fileBatch?.opts || {};
if (!batch) { console.error("unknown batch", batchName, "known:", Object.keys(BATCHES)); process.exit(1); }
const STATE = path.join(__dirname, "..", "build", `action_${batchName}.json`);
const state = fs.existsSync(STATE) ? JSON.parse(fs.readFileSync(STATE, "utf8")) : {};
const save = () => { fs.mkdirSync(path.dirname(STATE), { recursive: true }); fs.writeFileSync(STATE, JSON.stringify(state, null, 1)); };
const get = tabId => must(call("workbench.get", undefined, ["--tab-id", tabId]), "get");

if (mode === "setup") {
  for (const [id, c] of Object.entries(batch)) {
    if (state[id]) { console.log("skip", c.title); continue; }
    const tabId = must(call("workbench.new", {
      name: "动作版·" + c.title, width: 1152, height: 896,
      params: { model: "nai-diffusion-5-full", effort: "High", steps: 28, scale: 5, rescale: 0, sampler: "k_euler_ancestral", quality: "Standard", uc: "Heavy" },
    }), "new").tab.id;
    must(call("prompt.set", { tabId, scope: "base:prompt", text: (OPTS.style || STYLE) + ", " + c.scene, expectedRevision: get(tabId).tab.revision }), "prompt");
    let neg = (OPTS.neg || NEG) + (c.char === "hand" ? NEG_HAND : c.char === "none" ? NEG_NONE : "");
    for (const t of (c.negDrop || [])) neg = neg.split(", ").filter(x => x !== t).join(", ");
    must(call("prompt.set", { tabId, scope: "base:undesired", text: neg, expectedRevision: get(tabId).tab.revision }), "neg");
    if (c.char !== "none") {
      must(call("character.add", { tabId, name: "九千秋", expectedRevision: get(tabId).tab.revision }), "char");
      const g = get(tabId);
      const scope = g.document.scopes.map(x => x.scope.key).find(k => k.startsWith("character:") && k.endsWith(":prompt"));
      must(call("prompt.set", { tabId, scope, text: c.char === "hand" ? CHAR_HAND : CHAR_FULL, expectedRevision: g.tab.revision }), "char prompt");
    }
    const addRef = (p, type, strength) => {
      must(call("reference.add-precise", { tabId, path: p, type, expectedRevision: get(tabId).tab.revision }), "ref " + p);
      const ref = get(tabId).tab.project.references.precise.at(-1);
      must(call("reference.set", { tabId, id: ref.id, strength, type }), "ref set");
    };
    addRef(STYLE_REF, "style", 0.59);
    if (c.char !== "none") addRef(DESIGN_REF, "character&style", 0.58);
    state[id] = { title: c.title, tabId, char: c.char, scene: c.scene };
    save();
    console.log("ok", c.title, tabId, "refs", get(tabId).tab.project.references.precise.length);
  }
} else if (mode === "start") {
  const n = parseInt(countArg || "1", 10);
  for (const o of Object.values(state)) {
    if (o.jobId) { console.log("skip (already started)", o.title); continue; }
    const r = must(call("generate.start", { tabId: o.tabId, count: n, expectedRevision: get(o.tabId).tab.revision }), "start");
    o.jobId = r.id; save();
    console.log(o.title, r.id, r.state, "estimate", r.estimate);
  }
} else if (mode === "retry") {
  // 重新提交失败的任务（例如被每日花费上限挡下的）；已完成的不动
  const n = parseInt(countArg || "1", 10);
  for (const o of Object.values(state)) {
    if (!o.jobId || o.state !== "failed") continue;
    const r = must(call("generate.start", { tabId: o.tabId, count: n, expectedRevision: get(o.tabId).tab.revision }), "start");
    o.failedJobs = (o.failedJobs || []).concat(o.jobId);
    o.jobId = r.id; o.state = r.state; o.error = ""; save();
    console.log("retry", o.title, r.id, r.state);
  }
} else if (mode === "status") {
  const dir = `E:/Qianqiu/卡图/候选/${batchName}`;
  fs.mkdirSync(dir, { recursive: true });
  let pending = 0;
  for (const [id, o] of Object.entries(state)) {
    if (!o.jobId) continue;
    const j = must(call("generate.status", { id: o.jobId }), "status").jobs[0];
    o.state = j.state; o.error = j.error;
    if (j.state === "completed" && !o.paths) {
      o.paths = j.images.map(i => must(call("library.get", undefined, ["--id", i]), "lib").project.image_path);
      o.paths.forEach((p, k) => fs.copyFileSync(p, `${dir}/${id}_${k + 1}.png`));
    }
    if (!["completed", "failed", "cancelled", "canceled"].includes(j.state)) pending++;
    console.log(o.title.padEnd(8), j.state, o.error || "", (o.paths || []).length);
  }
  save();
  console.log("pending", pending);
} else {
  console.log("usage: node action_batch.js setup|start|status <batch> [count]");
}

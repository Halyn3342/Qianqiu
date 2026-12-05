// 卡图"动作版"测试：黑爪 = 从她背后伸出的黑色丝带，末端化为武器/盾。
// 每张卡新建一个工作台标签页：V5 Full + 精确参考（刀刃之舞，仅风格）+ 角色提示词（立绘定稿外观）。
// 用法：node action_test.js setup   建草稿（不生成）
//       node action_test.js start   每张生成 1 张
//       node action_test.js status  查询结果
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const REF = "E:\\Qianqiu\\风格参考\\blade_dance.png";

const STYLE = "game card illustration, western vector illustration, lineless, no outlines, flat colors, clean shapes, glowing colored outline around the subject, simple background, two-tone background, large soft shapes in background, subtle gradient, vibrant colors, minimal detail, no text, dynamic action, dynamic angle, diagonal composition";
const CHARACTER = "1.2::late teens::, slender, normal proportions, pale skin, 1.4::waist-length hair::, straight hair, light purple hair, lavender hair, blunt bangs, sidelocks reaching chest, light purple eyes, sleepy eyes, eye highlights, calm, neutral expression, black inner dress, single white cloth panel covering only the front of torso, no buttons, wide white sleeves, sleeves past fingers, light blue-purple sleeve lining, black collar, orange braided cord tied around collarbone, tassels hanging, black pleated short skirt";
const NEG = "nsfw, lowres, text, watermark, signature, logo, lineart, black outlines, thick outlines, ink, manga, speed lines, cluttered, busy background, abstract, 3d, photorealistic, painterly, sketch, texture, noise, blurry, mecha, robot, armor, monochrome, desaturated, multiple girls, extra arms, bad hands, very long hair, absurdly long hair";

const CARDS = {
  qianqiu_attack: { title: "打击", scene: "1girl, solo, from behind, upper body, several long glossy black ribbons extending from her back, the ribbon ends sharpened into spikes striking forward, red and purple glitch effect on the ribbon edges, chromatic aberration, smooth purple motion trail, deep violet and magenta background" },
  qianqiu_musket: { title: "化形·长枪", scene: "1girl, solo, from side, glossy black ribbons extending from her back, one ribbon end transformed into a long spear piercing through an enemy's shield, the shield shattering into shards, dark enemy silhouette, red and purple glitch effect on the ribbon edges, chromatic aberration, crimson background" },
  qianqiu_block: { title: "防御", scene: "1girl, solo, upper body, glossy black ribbons extending from her back and wrapping around in front of her, forming a kite shield that protects her, red and purple glitch effect on the shield edges, chromatic aberration, cobalt blue and indigo background" },
};

const state = fs.existsSync(STATE) ? JSON.parse(fs.readFileSync(STATE, "utf8")) : {};
const save = () => { fs.mkdirSync(require("path").dirname(STATE), { recursive: true }); fs.writeFileSync(STATE, JSON.stringify(state, null, 1)); };
const get = tabId => must(call("workbench.get", undefined, ["--tab-id", tabId]), "get");

const mode = process.argv[2];
if (mode === "setup") {
  for (const [id, c] of Object.entries(CARDS)) {
    if (state[id]) { console.log("skip", c.title); continue; }
    const created = must(call("workbench.new", {
      name: "动作版·" + c.title, width: 1152, height: 896,
      params: { model: "nai-diffusion-5-full", effort: "High", steps: 28, scale: 5, rescale: 0, sampler: "k_euler_ancestral", quality: "Standard", uc: "Heavy" },
    }), "new");
    const tabId = created.tab.id;
    must(call("prompt.set", { tabId, scope: "base:prompt", text: STYLE + ", " + c.scene, expectedRevision: get(tabId).tab.revision }), "prompt");
    must(call("prompt.set", { tabId, scope: "base:undesired", text: NEG, expectedRevision: get(tabId).tab.revision }), "neg");
    must(call("character.add", { tabId, name: "九千秋", expectedRevision: get(tabId).tab.revision }), "char");
    const g = get(tabId);
    const scope = g.document.scopes.map(x => x.scope.key).find(k => k.startsWith("character:") && k.endsWith(":prompt"));
    must(call("prompt.set", { tabId, scope, text: CHARACTER, expectedRevision: g.tab.revision }), "char prompt");
    must(call("reference.add-precise", { tabId, path: REF, type: "style", expectedRevision: get(tabId).tab.revision }), "ref");
    const ref = get(tabId).tab.project.references.precise.at(-1);
    must(call("reference.set", { tabId, id: ref.id, strength: 0.59, type: "style" }), "ref set");
    state[id] = { title: c.title, tabId };
    save();
    const chk = get(tabId);
    console.log("ok", c.title, tabId, "scopes", chk.document.scopes.map(x => x.scope.key).join(" "),
      "ref", JSON.stringify((({ thumbnail, ...r }) => r)(chk.tab.project.references.precise.at(-1))));
  }
} else if (mode === "start") {
  for (const o of Object.values(state)) {
    if (o.jobId) { console.log("skip", o.title); continue; }
    const r = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: get(o.tabId).tab.revision }), "start");
    o.jobId = r.id; save();
    console.log(o.title, r.id, r.state, "estimate", r.estimate);
  }
} else if (mode === "status") {
  for (const o of Object.values(state)) {
    const j = must(call("generate.status", { id: o.jobId }), "status").jobs[0];
    if (j.state === "completed") o.paths = j.images.map(i => must(call("library.get", undefined, ["--id", i]), "lib").project.image_path);
    save();
    console.log(o.title, j.state, JSON.stringify(o.paths || j.error));
  }
} else {
  console.log("usage: node action_test.js setup|start|status");
}

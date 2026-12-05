// 动作版 v2：丝带从她背后伸出；动作进行中；攻击/防御朝向镜头；冲击点特写。
// 复用 action_test.js 建好的标签页（build/action_test.json），改写基础提示词后各生成 1 张。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, flat colors, clean shapes, glowing colored outline around the subject, simple background, two-tone background, large soft shapes in background, subtle gradient, vibrant colors, minimal detail, no text, action shot, mid-action, dynamic angle, foreshortening, perspective";
const SCENES = {
  qianqiu_attack: "1girl, solo, in the background, many glossy black ribbons 1.3::growing out of her back::, the ribbons lunging toward the viewer, 1.2::attacking viewer::, incoming attack, the ribbon ends sharpened into spikes, extreme close-up of the spike tips in the foreground, red and purple glitch effect on the ribbon edges, chromatic aberration, impact sparks, deep violet and magenta background",
  qianqiu_musket: "1girl, solo, in the background, a glossy black ribbon 1.3::growing out of her back::, the ribbon end transformed into a long spear thrusting toward the viewer, 1.2::attacking viewer::, the spear tip piercing through a shield in the foreground, close-up of the shield shattering, shards flying toward the viewer, red and purple glitch effect on the ribbon edges, chromatic aberration, crimson background",
  qianqiu_block: "1girl, solo, behind the shield, glossy black ribbons 1.3::growing out of her back:: and wrapping forward, forming a large kite shield thrust toward the viewer, the shield in the foreground, an enemy sword clashing against the shield from the viewer's side, bright sparks at the impact point, red and purple glitch effect on the shield edges, chromatic aberration, cobalt blue and indigo background",
};
for (const [id, scene] of Object.entries(SCENES)) {
  const o = s[id];
  const g = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get");
  must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + scene, expectedRevision: g.tab.revision }), "prompt " + id);
  const rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get2").tab.revision;
  const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: rev }), "start " + id);
  o.history = o.history || [];
  if (o.jobId) o.history.push({ jobId: o.jobId, paths: o.paths });
  o.jobId = job.id; o.paths = undefined; o.v2Scene = scene;
  console.log(o.title, job.id, job.state, "estimate", job.estimate);
}
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));

// 打击 v6：保留 v5 构图（只露手、指向左前方），黑爪改为 3–4 根粗重弯爪汇聚一点，加粗重拖尾、冲击波环和命中爆发。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const o = s.qianqiu_attack;
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, impact effect, dynamic angle, foreshortening, perspective";
const SCENE = "1.3::hand focus::, close-up, 1.2::head out of frame::, a pale hand reaching out from a wide white sleeve, pointing toward the viewer's left, foreshortening, glossy black ribbons coming from behind her, 1.3::three massive thick black claws::, heavy curved talon shape, 1.2::the claws converge on a single point::, the front claw tip large and close to the viewer, 1.3::thick solid motion trails behind each claw::, air shockwave rings around the claws, 1.2::a violent impact burst where the claw tips meet::, shattered fragments flying outward, red and purple glitch effect on the claw edges, chromatic aberration, deep violet and magenta background";
const g = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get");
must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + SCENE, expectedRevision: g.tab.revision }), "prompt");
const rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: rev }), "start");
o.history.push({ jobId: o.jobId, paths: o.paths });
o.jobId = job.id; o.paths = undefined; o.v6Scene = SCENE;
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));
console.log(o.title, job.id, job.state, "estimate", job.estimate);

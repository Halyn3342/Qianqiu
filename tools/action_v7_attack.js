// 打击 v7：保留 v6 构图（只露手、朝左前下方指），黑爪改为锋利刀刃状；去掉命中点，改为刺出的加速度感；大致指向同一方向即可。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const o = s.qianqiu_attack;
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, dynamic angle, foreshortening, perspective";
const SCENE = "1.3::hand focus::, close-up, 1.2::head out of frame::, a pale hand reaching out from a wide white sleeve, pointing toward the viewer's lower left, foreshortening, glossy black ribbons coming from behind her, 1.3::three or four thick black claws::, 1.3::tapered, blade-like edges, sharp pointed tips::, the claws thrusting forward in roughly the same direction, 1.2::sense of acceleration::, long thick motion trails behind each claw, air shockwave rings around the claws, the sharp claw tips clearly visible, red and purple glitch effect on the claw edges, chromatic aberration, deep violet and magenta background";
const g = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get");
must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + SCENE, expectedRevision: g.tab.revision }), "prompt");
const rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: rev }), "start");
o.history.push({ jobId: o.jobId, paths: o.paths });
o.jobId = job.id; o.paths = undefined; o.v7Scene = SCENE;
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));
console.log(o.title, job.id, job.state, "estimate", job.estimate);

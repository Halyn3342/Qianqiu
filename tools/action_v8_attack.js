// 打击 v8：v6 的结构（丝带从身后越过手臂伸出）+ v7 的锋利刀刃形状；排除"指尖长爪"。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const o = s.qianqiu_attack;
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, dynamic angle, foreshortening, perspective";
const SCENE = "1.3::hand focus::, close-up, 1.2::head out of frame::, a pale hand reaching out from a wide white sleeve, pointing toward the viewer's lower left, foreshortening, 1.4::three or four long black ribbons coming from behind her shoulder, passing over her arm::, 1.3::the end of each ribbon hardens into a black blade-like claw::, tapered, sharp pointed tips, the ribbon-claws thrusting forward past her hand in roughly the same direction, 1.2::sense of acceleration::, long thick motion trails behind each claw, air shockwave rings, red and purple glitch effect on the claw edges, chromatic aberration, deep violet and magenta background";
const NEG_EXTRA = "claws on fingers, fingernails, long nails, claw gloves, blades attached to hand";
const get = () => must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get");
must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + SCENE, expectedRevision: get().tab.revision }), "prompt");
const neg = must(call("prompt.copy", { tabId: o.tabId, scope: "base:undesired" }), "neg read").text;
if (!neg.includes("claws on fingers")) must(call("prompt.set", { tabId: o.tabId, scope: "base:undesired", text: neg + ", " + NEG_EXTRA, expectedRevision: get().tab.revision }), "neg");
const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: get().tab.revision }), "start");
o.history.push({ jobId: o.jobId, paths: o.paths });
o.jobId = job.id; o.paths = undefined; o.v8Scene = SCENE;
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));
console.log(o.title, job.id, job.state, "estimate", job.estimate);

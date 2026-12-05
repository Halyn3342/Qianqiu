// 打击 v4：给攻击一个落点（刺进地面/敌人，冲击波、裂纹、碎片），一根主爪 + 几根小爪同时刺向同一落点。
// 只改基础提示词，保留用户在标签页里加的参考图。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const o = s.qianqiu_attack;
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, impact effect, motion smear, shockwave, dynamic angle, foreshortening, perspective";
const SCENE = "1girl, solo, upper body, black ribbons 1.3::growing out of her back::, one large ribbon and three smaller ribbons arc over her shoulder, 1.3::each ribbon tip hardened into a sharp black claw::, 1.3::all claws stabbing down into the same point on the ground in the foreground::, 1.2::the impact point is the focus::, cracked ground, shockwave ring, debris flying up, impact flash, smooth purple motion smears along the strikes, red and purple glitch effect on the claw edges, chromatic aberration, deep violet and magenta background";
let rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + SCENE, expectedRevision: rev }), "prompt");
console.log("estimate", JSON.stringify(must(call("generate.estimate", { tabId: o.tabId, count: 1 }), "est")));
rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: rev }), "start");
o.history = o.history || [];
if (o.jobId) o.history.push({ jobId: o.jobId, paths: o.paths });
o.jobId = job.id; o.paths = undefined; o.v4Scene = SCENE;
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));
console.log(o.title, job.id, job.state);

// 打击 v9：避免"手 + claw"被理解成指尖长爪 —— 不用 claw 一词改称 blade；食指指向、其余手指蜷起；丝带横跨画面上方，刃远离手。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const o = s.qianqiu_attack;
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, dynamic angle, foreshortening, perspective";
const SCENE = "close-up, 1.2::head out of frame::, her arm in a wide white sleeve extends from the right edge of the frame, 1.3::hand pointing with index finger, other fingers curled::, 1.4::three long continuous black ribbons stretch from behind her shoulder across the upper part of the frame::, 1.3::each ribbon ends in a long sharp black blade::, tapered, the blades are away from her hand, the blades thrusting toward the lower left in roughly the same direction as she points, 1.2::sense of acceleration::, long motion trails behind the blades, air shockwave rings, red and purple glitch effect on the blade edges, chromatic aberration, deep violet and magenta background";
const NEG = "nsfw, lowres, text, watermark, signature, logo, lineart, black outlines, thick outlines, ink, manga, speed lines, cluttered, abstract, 3d, photorealistic, painterly, sketch, texture, noise, blurry, mecha, robot, armor, monochrome, desaturated, multiple girls, extra arms, extra fingers, bad hands, face, eyes, head, hair, full body, upper body, wooden shield, metal shield, held weapon, holding weapon, 1.3::claws, fingernails, long nails, claws on fingers, claw gloves, blades attached to fingers::, spread fingers";
const get = () => must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get");
must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + SCENE, expectedRevision: get().tab.revision }), "prompt");
must(call("prompt.set", { tabId: o.tabId, scope: "base:undesired", text: NEG, expectedRevision: get().tab.revision }), "neg");
const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: get().tab.revision }), "start");
o.history.push({ jobId: o.jobId, paths: o.paths });
o.jobId = job.id; o.paths = undefined; o.v9Scene = SCENE;
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));
console.log(o.title, job.id, job.state, "estimate", job.estimate);

// 打击 v5：只露她的一只手（白色大袖），指向画面左前方；几根黑爪从身后掠过手臂，朝手指方向刺向镜头。
// 保留标签页里的参考图；角色提示词缩成"手 + 袖子"，反向排除脸和全身。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const o = s.qianqiu_attack;
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, impact effect, motion smear, dynamic angle, foreshortening, perspective";
const SCENE = "1.3::hand focus::, close-up, 1.2::head out of frame::, a pale hand reaching out from a wide white sleeve, pointing toward the viewer's left, foreshortening, several glossy black ribbons coming from behind her, rushing past her arm, 1.3::the ribbon tips hardened into sharp black claws::, 1.3::the claws stabbing toward the viewer in the direction she points::, the claw tips in the foreground, smooth purple motion smears along the claws, red and purple glitch effect on the claw edges, chromatic aberration, deep violet and magenta background";
const HAND = "pale skin, slender hand, wide white sleeve, sleeve past wrist, light blue-purple sleeve lining";
const NEG = "nsfw, lowres, text, watermark, signature, logo, lineart, black outlines, thick outlines, ink, manga, speed lines, cluttered, abstract, 3d, photorealistic, painterly, sketch, texture, noise, blurry, mecha, robot, armor, monochrome, desaturated, multiple girls, extra arms, extra fingers, bad hands, face, eyes, head, hair, full body, upper body, wooden shield, metal shield, held weapon, holding weapon";

const get = () => must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get");
let g = get();
must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + SCENE, expectedRevision: g.tab.revision }), "prompt");
g = get();
const charScope = g.document.scopes.map(x => x.scope.key).find(k => k.startsWith("character:") && k.endsWith(":prompt"));
o.savedCharacterPrompt = o.savedCharacterPrompt || must(call("prompt.copy", { tabId: o.tabId, scope: charScope }), "copy char").text;
must(call("prompt.set", { tabId: o.tabId, scope: charScope, text: HAND, expectedRevision: g.tab.revision }), "char");
g = get();
must(call("prompt.set", { tabId: o.tabId, scope: "base:undesired", text: NEG, expectedRevision: g.tab.revision }), "neg");
const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: get().tab.revision }), "start");
o.history = o.history || [];
if (o.jobId) o.history.push({ jobId: o.jobId, paths: o.paths });
o.jobId = job.id; o.paths = undefined; o.v5Scene = SCENE;
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));
console.log(o.title, job.id, job.state, "estimate", job.estimate);

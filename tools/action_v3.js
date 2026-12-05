// 动作版 v3：以"丝带化成的武器"为主角、人物作陪衬；画风加入多层明暗与冲击特效；丝带本身变成武器。
const fs = require("fs");
const { call, must } = require("./nai.js");
const STATE = __dirname + "/../build/action_test.json";
const s = JSON.parse(fs.readFileSync(STATE, "utf8"));
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, impact effect, motion smear, shockwave, dynamic angle, foreshortening, perspective";
const NEG = "nsfw, lowres, text, watermark, signature, logo, lineart, black outlines, thick outlines, ink, manga, speed lines, cluttered, abstract, 3d, photorealistic, painterly, sketch, texture, noise, blurry, mecha, robot, armor, monochrome, desaturated, multiple girls, extra arms, bad hands, very long hair, absurdly long hair, wooden shield, metal shield, held weapon, holding weapon, holding shield, holding spear";
const SCENES = {
  qianqiu_attack: "1girl, solo, upper body, a black ribbon 1.3::growing out of her back:: rises above her, 1.3::the ribbon's tip hardens into a single huge black claw::, the claw stabbing downward from the top of the frame, the claw dominates the frame, smooth purple motion smear along the strike, red and purple glitch effect on the claw edges, chromatic aberration, impact burst at the claw tip, deep violet and magenta background",
  qianqiu_musket: "1girl, solo, 1.3::from above::, high angle, view from upper right looking down at her, a black ribbon 1.3::growing out of her back::, 1.3::the ribbon hardens into a huge black spear::, the spear occupies most of the frame, diagonal, the spearhead in the foreground, foreshortening, red and purple glitch effect on the spear edges, chromatic aberration, shockwave, crimson background",
  qianqiu_block: "1girl, solo, upper body, black ribbons 1.3::growing out of her back::, 1.3::the ribbons woven together into a huge black shield::, the shield in the foreground on the right side, 1.2::the shield covers the right half of the frame::, blocking the camera, impact sparks on the shield, red and purple glitch effect on the shield edges, chromatic aberration, cobalt blue and indigo background",
};
for (const [id, scene] of Object.entries(SCENES)) {
  const o = s[id];
  let rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
  must(call("prompt.set", { tabId: o.tabId, scope: "base:prompt", text: STYLE + ", " + scene, expectedRevision: rev }), "prompt " + id);
  rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
  must(call("prompt.set", { tabId: o.tabId, scope: "base:undesired", text: NEG, expectedRevision: rev }), "neg " + id);
  rev = must(call("workbench.get", undefined, ["--tab-id", o.tabId]), "get").tab.revision;
  const job = must(call("generate.start", { tabId: o.tabId, count: 1, expectedRevision: rev }), "start " + id);
  o.history = o.history || [];
  if (o.jobId) o.history.push({ jobId: o.jobId, paths: o.paths });
  o.jobId = job.id; o.paths = undefined; o.v3Scene = scene;
  console.log(o.title, job.id, job.state, "estimate", job.estimate);
}
fs.writeFileSync(STATE, JSON.stringify(s, null, 1));

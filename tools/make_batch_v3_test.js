// 2026-12-07 用户审阅后的新写法测试：每张卡要看得出"谁、用什么、对谁做了什么"。
// 生成 build/batch_v3_test.json，供 action_batch.js 使用。
const fs = require("fs");
const path = require("path");
const STYLE = "game card illustration, western vector illustration, lineless, no outlines, cel shading, layered cel shading, multiple shading tones, bright highlights, glowing colored outline around the subject, dramatic lighting, dynamic background with large swirling shapes, two-tone background, subtle gradient, vibrant colors, no text, action shot, mid-action, impact effect, motion smear, dynamic angle, foreshortening, perspective";
const DETAIL = "highly detailed, intricate details, floating particles, embers, glitch pixel fragments, small debris, layered depth, foreground and background elements, multiple light sources, secondary rim light in a contrasting color";
const NEG = "nsfw, lowres, text, watermark, signature, logo, lineart, black outlines, thick outlines, ink, manga, speed lines, messy composition, abstract, 3d, photorealistic, painterly, sketch, texture, noise, blurry, mecha, robot, armor, monochrome, desaturated, multiple girls, extra arms, bad hands, very long hair, absurdly long hair, wooden shield, metal shield, held weapon, holding weapon, holding shield, holding spear, modern objects, smartphone, can, shoes, electronics, claws on fingers, attacking with hair";
const RIB = "1.3::black ribbons growing out of her back::, the ribbons have an iridescent purple sheen and faint glowing red cracks";
const ENEMY = "a hulking dark monster with glowing red eyes, clearly visible head, torso and arms";
const G = "red and purple glitch effect, chromatic aberration";

const cards = {
  qianqiu_read: { title: "读取", char: "full", scene: `1girl, solo, upper body, she holds open a red thread-bound book, 1.3::a giant translucent clock face behind her with the hands spinning backward::, 1.2::a ghostly translucent silhouette of her past self overlapping her body::, glowing golden time particles flowing from the book into her, ${RIB} rising behind her, empowered aura, ${G}, deep purple and gold background` },
  qianqiu_multi_stab: { title: "多重刺击", char: "full", scene: `1girl, solo, 1.3::from above, high angle looking down::, she stands at the center, ${RIB}, 1.3::several ribbons lash out as sharp spikes and stab ${ENEMY} in front of her multiple times::, several impact points on the body of the monster, cracked stone floor, ${G}, teal and dark blue background` },
  qianqiu_sensitive_strike: { title: "敏感打击", char: "full", scene: `1girl, solo, side view, dynamic pose, ${RIB}, 1.3::one ribbon hardens into a sharp spike and strikes the exposed side of the waist of ${ENEMY}::, 1.2::the weak point marked with a glowing purple crosshair::, glitch error pixels bursting out of the hit point, the monster recoiling in pain, ${G}, gold and dark teal background` },
  qianqiu_shadow_strike: { title: "影击", char: "full", scene: `1girl, solo, dynamic pose, 1.3::she and a translucent dark phantom copy of herself attack ${ENEMY} one after the other::, the phantom slightly behind and offset from her, both sending ribbon spikes into the monster, ${RIB}, purple afterimage trail, ${G}, slate grey and amber background` },
  qianqiu_one_hand: { title: "化形·片手", char: "full", scene: `1girl, solo, battle stance, ${RIB}, 1.3::the ribbons form a short black sword on her right side and a round black shield on her left side::, sword and shield, 1.2::she blocks the claw of ${ENEMY} with the ribbon shield while the ribbon sword slashes the monster::, sparks at the block, ${G}, slate blue and violet background` },
};

fs.writeFileSync(path.join(__dirname, "..", "build", "batch_v3_test.json"),
  JSON.stringify({ opts: { style: STYLE + ", " + DETAIL, neg: NEG }, cards }, null, 1));
console.log("ok", Object.keys(cards).length);

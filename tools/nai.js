// NovelAI Prompt Studio 命令行包装：参数原样传递（不经过 shell），返回解析后的 JSON。
// 用法：node tools\nai.js <command> [json对象字符串]
//       require("./nai.js").call(cmd, obj, extraArgs)
const { spawnSync } = require("child_process");
const EXE = "D:\\NovelAI\\NovelAI Prompt Studio\\NovelAI Prompt Studio.exe";
const MJS = "C:\\Users\\qianl\\AppData\\Roaming\\NovelAI Prompt Studio\\agent-tool\\agent\\nai-studio.mjs";

function call(cmd, obj, extraArgs = []) {
  const args = [MJS, cmd, ...extraArgs];
  if (obj !== undefined) args.push("--json", JSON.stringify(obj));
  const r = spawnSync(EXE, args, { env: { ...process.env, ELECTRON_RUN_AS_NODE: "1" }, encoding: "utf8", maxBuffer: 64 * 1024 * 1024 });
  const out = (r.stdout || "").trim();
  try { return JSON.parse(out); } catch { return { ok: false, raw: out, stderr: r.stderr }; }
}

function must(res, what) {
  if (!res.ok) { console.error("FAILED:", what, JSON.stringify(res).slice(0, 600)); process.exit(1); }
  return res.data;
}
module.exports = { call, must };

if (require.main === module) {
  const [cmd, json] = process.argv.slice(2);
  const res = call(cmd, json ? JSON.parse(json) : undefined);
  const trunc = (k, v) => (typeof v === "string" && v.length > 200 ? v.slice(0, 200) + "…" : v);
  console.log(JSON.stringify(res, trunc, 1).slice(0, 12000));
}

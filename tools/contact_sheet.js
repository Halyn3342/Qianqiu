// 把一个批次的候选图拼成一张带卡名的对比图，方便一次看完。
// 用法：node contact_sheet.js <批次名> [列数=4] [起始序号] [张数]   输出 build/sheet_<批次名>.png
const fs = require("fs");
const path = require("path");
const { spawnSync } = require("child_process");
const [batch, colsArg, fromArg, countArg] = process.argv.slice(2);
const state = JSON.parse(fs.readFileSync(path.join(__dirname, "..", "build", `action_${batch}.json`), "utf8"));
const dir = `E:\\Qianqiu\\卡图\\候选\\${batch}`;
const items = Object.entries(state).map(([id, o]) => ({ title: o.title, file: path.join(dir, `${id}_1.png`) })).filter(x => fs.existsSync(x.file)).slice(parseInt(fromArg || "0", 10), parseInt(fromArg || "0", 10) + parseInt(countArg || "999", 10));
const out = path.join(__dirname, "..", "build", `sheet_${batch}${fromArg ? "_" + fromArg : ""}.png`);
const cols = parseInt(colsArg || "4", 10);
const list = items.map(x => `@('${x.title}','${x.file}')`).join(",");
const ps = `
Add-Type -AssemblyName System.Drawing
$items=@(${list}); $cols=${cols}; $w=440; $h=342; $rows=[math]::Ceiling($items.Count/$cols)
$bmp=New-Object System.Drawing.Bitmap ($cols*($w+8)),($rows*($h+26)); $g=[System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::White); $g.InterpolationMode='HighQualityBicubic'; $font=New-Object System.Drawing.Font 'Microsoft YaHei',12
for($i=0;$i -lt $items.Count;$i++){ $x=($i%$cols)*($w+8); $y=[math]::Floor($i/$cols)*($h+26)
  $im=[System.Drawing.Image]::FromFile($items[$i][1]); $g.DrawImage($im,$x,$y+24,$w,$h); $im.Dispose()
  $g.DrawString($items[$i][0],$font,[System.Drawing.Brushes]::Black,$x,$y+2) }
$g.Dispose(); $bmp.Save('${out}'); $bmp.Dispose()`;
const r = spawnSync("powershell", ["-NoProfile", "-Command", ps], { encoding: "utf8" });
if (r.status !== 0) { console.error(r.stderr); process.exit(1); }
console.log(out, items.length);

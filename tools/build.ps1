<#
.SYNOPSIS
  一键构建九千秋模组：编译 DLL、导出 pck，可选部署到游戏 mods 文件夹。

.DESCRIPTION
  1. dotnet build -c Release
  2. Godot 无界面导出 pck（会自动导入新加入的图片，不需要打开编辑器）
  3. 加 -Deploy 时：先把 mods\Qianqiu 里现有的 dll/pck/json 备份到本项目 build\deploy_backup\<时间>\，再复制新文件进去。
     （备份不放在 mods 里，避免游戏把备份里的 Qianqiu.json 当成第二个模组加载。）

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\build.ps1
  powershell -ExecutionPolicy Bypass -File tools\build.ps1 -Deploy
#>
param(
    [switch]$Deploy,
    [string]$Godot = "D:\Godot_v4.5.1-stable_mono_win64\Godot_v4.5.1-stable_mono_win64_console.exe",
    [string]$GameDir = "H:\SteamLibrary\steamapps\common\Slay the Spire 2"
)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
$buildDir = Join-Path $repo "build"
New-Item -ItemType Directory -Force $buildDir | Out-Null

Write-Host "== 1/3 编译 DLL" -ForegroundColor Cyan
dotnet build (Join-Path $repo "Qianqiu.csproj") -c Release -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "编译失败，请把上面的错误发给 Claude。" }
$dll = Join-Path $repo ".godot\mono\temp\bin\Release\Qianqiu.dll"
Copy-Item $dll $buildDir -Force

Write-Host "== 2/3 导出 pck" -ForegroundColor Cyan
if (-not (Test-Path $Godot)) { throw "找不到 Godot：$Godot（用 -Godot 参数指定路径）" }
$pck = Join-Path $buildDir "Qianqiu.pck"
& $Godot --headless --path $repo --export-pack "Windows Desktop" $pck 2>&1 | Out-Null
if (-not (Test-Path $pck) -or (Get-Item $pck).LastWriteTime -lt (Get-Date).AddMinutes(-5)) { throw "pck 导出失败。" }
Copy-Item (Join-Path $repo "Qianqiu.json") $buildDir -Force
Write-Host ("产物在 {0}：Qianqiu.dll / Qianqiu.pck / Qianqiu.json" -f $buildDir)

if (-not $Deploy) {
    Write-Host "== 3/3 跳过部署（需要部署时加 -Deploy）" -ForegroundColor Cyan
    return
}

Write-Host "== 3/3 部署到游戏" -ForegroundColor Cyan
$modDir = Join-Path $GameDir "mods\Qianqiu"
New-Item -ItemType Directory -Force $modDir | Out-Null
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
$backup = Join-Path $buildDir "deploy_backup\$stamp"
$toBackup = @("Qianqiu.dll", "Qianqiu.pck", "Qianqiu.json") | Where-Object { Test-Path (Join-Path $modDir $_) }
if ($toBackup) {
    New-Item -ItemType Directory -Force $backup | Out-Null
    foreach ($f in $toBackup) { Copy-Item (Join-Path $modDir $f) $backup }
    Write-Host "旧文件已备份到 $backup"
}
foreach ($f in @("Qianqiu.dll", "Qianqiu.pck", "Qianqiu.json")) { Copy-Item (Join-Path $buildDir $f) $modDir -Force }
Write-Host "已部署到 $modDir。启动游戏即可测试；如需回退，把备份文件夹里的文件复制回去。"

<#
.SYNOPSIS
  导入卡图：把挑好的图居中裁成 1000x760（原版卡图规格；先古卡为 606x852 竖版），保存到 Qianqiu\Images\Cards\。

.DESCRIPTION
  输入文件夹里的图片可以用两种方式命名：
    - 文件名：qianqiu_attack.png
    - 中文卡名：打击.png
  对照表在 tools\card_art_names.json（由卡图清单生成）。
  支持 png / jpg / jpeg / bmp。同名卡图会被覆盖（用于替换旧图）。
  导入完成后需要重新导出 pck，游戏里才能看到。

.PARAMETER InputDir
  放挑好的图的文件夹。

.PARAMETER Anchor
  裁剪时纵向保留哪一部分：Center（默认）、Top、Bottom。
  NovelAI 1152x896 的图只需要上下各裁掉约 10 像素，一般用默认即可。

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\import_card_art.ps1 -InputDir "E:\Qianqiu\CardArt"
#>
param(
    [Parameter(Mandatory = $true)][string]$InputDir,
    [ValidateSet("Center", "Top", "Bottom")][string]$Anchor = "Center"
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$repo = Split-Path -Parent $PSScriptRoot
$outDir = Join-Path $repo "Qianqiu\Images\Cards"
$mapPath = Join-Path $PSScriptRoot "card_art_names.json"
# 普通卡 1000x760；先古卡用竖版全画面卡框 606x852（同原版破击、腐化、守护者）
$fullArt = @{ "qianqiu_retrace.png" = $true; "qianqiu_apocalypse.png" = $true }

if (-not (Test-Path $InputDir)) { throw "找不到输入文件夹：$InputDir" }
New-Item -ItemType Directory -Force $outDir | Out-Null

# 中文卡名 -> 文件名；以及合法文件名集合
$titleToFile = @{}
$validFiles = @{}
(Get-Content $mapPath -Raw -Encoding UTF8 | ConvertFrom-Json).PSObject.Properties | ForEach-Object {
    $titleToFile[$_.Name] = $_.Value
    $validFiles[$_.Value.ToLowerInvariant()] = $true
}

function Resolve-CardFile([string]$baseName) {
    $asFile = ($baseName + ".png").ToLowerInvariant()
    if ($validFiles.ContainsKey($asFile)) { return $asFile }
    if ($titleToFile.ContainsKey($baseName)) { return $titleToFile[$baseName] }
    return $null
}

$imported = 0
$skipped = @()
$images = Get-ChildItem $InputDir -File | Where-Object { $_.Extension -match '^\.(png|jpe?g|bmp)$' }
foreach ($img in $images) {
    $target = Resolve-CardFile $img.BaseName
    if ($target -and $fullArt.ContainsKey($target)) { $targetW = 606; $targetH = 852 } else { $targetW = 1000; $targetH = 760 }
    if (-not $target) {
        $skipped += $img.Name
        continue
    }

    $src = [System.Drawing.Image]::FromFile($img.FullName)
    # NovelAI 偶尔生成带上下黑边（电影遮幅）的图：检测并切掉，再按比例裁剪
    $probe = New-Object System.Drawing.Bitmap $src
    function Test-DarkRow($bmp, $y) {
        $dark = 0; $n = 0
        for ($x = 0; $x -lt $bmp.Width; $x += 16) { $n++; if ($bmp.GetPixel($x, $y).GetBrightness() -lt 0.04) { $dark++ } }
        return ($dark / $n) -gt 0.95
    }
    $barTop = 0; while ($barTop -lt [int]($probe.Height / 4) -and (Test-DarkRow $probe $barTop)) { $barTop++ }
    $barBottom = 0; while ($barBottom -lt [int]($probe.Height / 4) -and (Test-DarkRow $probe ($probe.Height - 1 - $barBottom))) { $barBottom++ }
    if ($barTop -ge 8 -and $barBottom -ge 8) {
        $trim = New-Object System.Drawing.Rectangle 0, ($barTop + 4), $probe.Width, ($probe.Height - $barTop - $barBottom - 8)
        $trimmed = $probe.Clone($trim, $probe.PixelFormat)
        $src.Dispose(); $src = $trimmed
        Write-Host ("  切掉上下黑边：{0} / {1} 像素" -f $barTop, $barBottom)
    }
    $probe.Dispose()
    try {
        # 计算居中裁剪区域，使宽高比为 1000:760
        $srcRatio = $src.Width / $src.Height
        $dstRatio = $targetW / $targetH
        if ($srcRatio -gt $dstRatio) {
            $cropH = $src.Height
            $cropW = [int][Math]::Round($src.Height * $dstRatio)
            $cropX = [int](($src.Width - $cropW) / 2)
            $cropY = 0
        } else {
            $cropW = $src.Width
            $cropH = [int][Math]::Round($src.Width / $dstRatio)
            $cropX = 0
            switch ($Anchor) {
                "Top"    { $cropY = 0 }
                "Bottom" { $cropY = $src.Height - $cropH }
                default  { $cropY = [int](($src.Height - $cropH) / 2) }
            }
        }

        $dst = New-Object System.Drawing.Bitmap $targetW, $targetH, ([System.Drawing.Imaging.PixelFormat]::Format24bppRgb)
        $g = [System.Drawing.Graphics]::FromImage($dst)
        $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
        $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
        $srcRect = New-Object System.Drawing.Rectangle $cropX, $cropY, $cropW, $cropH
        $dstRect = New-Object System.Drawing.Rectangle 0, 0, $targetW, $targetH
        $g.DrawImage($src, $dstRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
        $g.Dispose()

        $outPath = Join-Path $outDir $target
        $existed = Test-Path $outPath
        $dst.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
        $dst.Dispose()
        $imported++
        $verb = if ($existed) { "替换" } else { "新增" }
        Write-Host ("[{0}] {1} -> {2}（原图 {3}x{4}）" -f $verb, $img.Name, $target, $src.Width, $src.Height)
    }
    finally {
        $src.Dispose()
    }
}

Write-Host ""
Write-Host "导入 $imported 张。"
if ($skipped.Count -gt 0) {
    Write-Host "以下文件没有对应的卡牌，已跳过（检查是否拼错）：" -ForegroundColor Yellow
    $skipped | ForEach-Object { Write-Host "  $_" }
}

# 列出仍缺图的卡
$missing = $titleToFile.GetEnumerator() | Where-Object { -not (Test-Path (Join-Path $outDir $_.Value)) } | Sort-Object Value
Write-Host ""
Write-Host ("还缺 {0} / {1} 张卡图。" -f @($missing).Count, $titleToFile.Count)
if (@($missing).Count -gt 0 -and @($missing).Count -le 30) {
    $missing | ForEach-Object { Write-Host ("  {0}（{1}）" -f $_.Key, $_.Value) }
}
Write-Host "导入后请重新导出 pck，游戏里才能看到新卡图。"

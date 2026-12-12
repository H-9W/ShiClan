# 氏族模组 · 一键装机（1.0.3）
# 把工程装进游戏 mods 目录，并清掉旧编译缓存（NML 会重新编译源码）。
$ErrorActionPreference = 'Stop'
$根 = Split-Path -Parent $PSScriptRoot
$游戏 = 'D:\世界盒子\OWL\OWL_worldboxGameLuncher\gameversion\worldbox-3cc852051617'
$mods = Join-Path $游戏 'worldbox_Data\StreamingAssets\mods'
$目标 = Join-Path $mods '氏族'
$编译缓存 = Join-Path $mods 'NML\CompiledMods'

if (-not (Test-Path $mods)) { throw "找不到 mods 目录：$mods" }
foreach ($子 in '', '图标', '源码', '工具\out') {
    $p = if ($子) { Join-Path $目标 $子 } else { $目标 }
    if (-not (Test-Path $p)) { New-Item -ItemType Directory -Path $p -Force | Out-Null }
}

Copy-Item (Join-Path $根 'mod.json') $目标 -Force
Copy-Item (Join-Path $根 'default_config.json') $目标 -Force
Copy-Item (Join-Path $根 '图标\*.png') (Join-Path $目标 '图标') -Force
Copy-Item (Join-Path $根 '源码\*.cs') (Join-Path $目标 '源码') -Force
Copy-Item (Join-Path $根 '工具\*.ps1'), (Join-Path $根 '工具\*.py') (Join-Path $目标 '工具') -Force -ErrorAction SilentlyContinue

foreach ($f in 'mod.json', 'default_config.json') {
    if (-not (Test-Path (Join-Path $目标 $f))) { throw "装机后缺 $f" }
}
$图标数 = (Get-ChildItem (Join-Path $目标 '图标') -Filter *.png).Count
$源码数 = (Get-ChildItem (Join-Path $目标 '源码') -Filter *.cs).Count
if ($图标数 -ne 5) { throw "图标应为 5 张，实际 $图标数" }
if ($源码数 -lt 20) { throw "源码数异常：$源码数" }

# 清旧缓存，逼 NML 重新编译（修仙模组的缓存也一并清掉）
$清 = @()
foreach ($n in 'QODER_CLAN.dll', 'QODER_CLAN.pdb', 'QODER_XIUXIAN.dll', 'QODER_XIUXIAN.pdb') {
    $p = Join-Path $编译缓存 $n
    if (Test-Path $p) { Remove-Item $p -Force; $清 += $n }
}
Write-Output ("已装到：" + $目标)
Write-Output ("  图标 {0} 张 ｜ 源码 {1} 个 ｜ 清缓存：{2}" -f $图标数, $源码数, (($清 -join '、')))

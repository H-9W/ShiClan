# 离线编译校验：把 源码\*.cs 编成一颗 DLL，只用来验语法与 API，不产副本。
# 门禁是 Framework 的 csc + /langversion:5 —— NML 现场编译用的 Roslyn 是新的，
# 但本机没有 Roslyn 的离线入口，所以先按最老的 C# 5 卡一遍：能过 C# 5，
# NML 那边（更宽的语法）一定也能过；反过来就不成立，所以这条门禁不能省。
#
# 两个坑写在这里，改脚本的人别再踩：
# ① 引用 Assembly-CSharp.dll 会与 Assembly-CSharp-Publicized.dll 撞同一个程序集名，
#    编译器会报 CS1704；所以 Managed 里的原版 Assembly-CSharp.dll 必须排除。
# ② 游戏本体是 .NET Framework 的 Mono 后端，用 Framework64 的 csc 才认这些引用。

$ErrorActionPreference = 'Stop'

$根 = Split-Path -Parent $PSScriptRoot
$游戏 = 'D:\世界盒子\OWL\OWL_worldboxGameLuncher\gameversion\worldbox-3cc852051617\worldbox_Data'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$输出目录 = Join-Path $PSScriptRoot 'out'
$输出 = Join-Path $输出目录 '氏族.dll'

if (-not (Test-Path $csc)) { throw "找不到 csc：$csc" }
if (-not (Test-Path $游戏)) { throw "找不到游戏目录：$游戏" }

New-Item -ItemType Directory -Force -Path $输出目录 | Out-Null

$引用 = @()
# 第三坑：Managed 目录里自带 mscorlib / System.* 等框架 DLL，和 csc 默认载入的框架同名，
# 直接全引会铺一片 CS1703「已导入具有相同标识的程序集」。按「框架目录里已有的名字」整批排除。
$框架名 = @{}
Get-ChildItem 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319' -Filter *.dll | ForEach-Object { $框架名[$_.Name] = $true }
Get-ChildItem (Join-Path $游戏 'Managed') -Filter *.dll | ForEach-Object {
    if ($_.Name -eq 'Assembly-CSharp.dll') { return }
    if ($框架名.ContainsKey($_.Name)) { return }
    $引用 += $_.FullName
}
$引用 += (Join-Path $游戏 'Managed\netstandard.dll')
$引用 += (Join-Path $游戏 'StreamingAssets\mods\NML\Assembly-CSharp-Publicized.dll')
$引用 += (Join-Path $游戏 'StreamingAssets\mods\NeoModLoader.dll')

$源码 = Get-ChildItem (Join-Path $根 '源码') -Filter *.cs | ForEach-Object { $_.FullName }
$参数 = @('/nologo', '/t:library', '/langversion:5', '/platform:anycpu', "/out:$输出")
foreach ($r in $引用) { $参数 += "/r:$r" }
$参数 += $源码

$日志 = & $csc @参数 2>&1
$码 = $LASTEXITCODE
$日志 | ForEach-Object { $_.ToString() }

if ($码 -ne 0) {
    "编译失败：退出码 $码"
    exit $码
}
"编译通过：$输出（{0:N0} 字节）" -f (Get-Item $输出).Length
exit 0

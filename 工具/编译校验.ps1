# 氏族模组 · 离线编译校验（C# 5 门禁，Publicized 程序集）
# 用法：& 工具\编译校验.ps1
# 说明：路径含中文与空格，csc 直传参数会被拆错，所以统一生成 rsp 响应文件再喂给 csc。
$ErrorActionPreference = 'Stop'
$根 = Split-Path -Parent $PSScriptRoot
$源码 = Join-Path $根 '源码'
$out = Join-Path $根 '工具\out'
$游戏 = 'D:\世界盒子\OWL\OWL_worldboxGameLuncher\gameversion\worldbox-3cc852051617'
$托管 = Join-Path $游戏 'worldbox_Data\Managed'
$mods = Join-Path $游戏 'worldbox_Data\StreamingAssets\mods'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$rsp = 'C:\Users\Y\AppData\Local\Temp\clan_build.rsp'

foreach ($p in $csc, $托管, $mods) { if (-not (Test-Path $p)) { throw "缺少：$p" } }
if (-not (Test-Path $out)) { New-Item -ItemType Directory -Path $out -Force | Out-Null }

$L = New-Object System.Collections.Generic.List[string]
foreach ($x in '/nologo', '/nostdlib+', '/target:library', '/langversion:5', '/utf8output', '/warn:4') { $L.Add($x) }
$L.Add('/out:"' + (Join-Path $out '氏族.dll') + '"')

# 框架与游戏程序集（用 NML 的 Publicized 版 Assembly-CSharp，才能访问 protected 成员）
$必引 = @(
    (Join-Path $托管 'mscorlib.dll'),
    (Join-Path $托管 'netstandard.dll'),
    (Join-Path $托管 'System.dll'),
    (Join-Path $托管 'System.Core.dll'),
    (Join-Path $托管 'System.Xml.dll')
)
$pub = Join-Path $mods 'NML\Assembly-CSharp-Publicized.dll'
if (Test-Path $pub) { $必引 += $pub } else { $必引 += (Join-Path $托管 'Assembly-CSharp.dll') }
$必引 += (Join-Path $托管 'Assembly-CSharp-firstpass.dll')
$必引 += (Join-Path $mods 'NeoModLoader.dll')
foreach ($p in $必引) {
    if (-not (Test-Path $p)) { throw "缺少引用：$p" }
    $L.Add('/r:"' + $p + '"')
}
Get-ChildItem $托管 -Filter 'UnityEngine*.dll' | ForEach-Object { $L.Add('/r:"' + $_.FullName + '"') }

$文件 = Get-ChildItem $源码 -Filter *.cs | Sort-Object Name
if ($文件.Count -eq 0) { throw "源码目录里没有 .cs：$源码" }
foreach ($f in $文件) { $L.Add('"' + $f.FullName + '"') }

[System.IO.File]::WriteAllText($rsp, ($L -join "`r`n"), (New-Object System.Text.UTF8Encoding($true)))
$日志 = & $csc /noconfig "@$rsp" 2>&1
$错误 = @($日志 | Where-Object { "$_" -match ': error ' })
$警告 = @($日志 | Where-Object { "$_" -match ': warning ' })
if ($错误.Count -gt 0) {
    $错误 | Select-Object -First 40 | ForEach-Object { Write-Output $_ }
    throw ("编译失败：$($错误.Count) 个错误，$($警告.Count) 个警告")
}
$目标 = Join-Path $out '氏族.dll'
$信息 = Get-Item $目标
Write-Output ("编译通过：{0}（{1:N0} 字节 / {2} 个源文件 / {3} 个警告）" -f $目标, $信息.Length, $文件.Count, $警告.Count)

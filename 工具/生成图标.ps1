# 生成模组自研图标：一张页签图 + 四张钮图。
# 为什么自己画：游戏自带图标是别人的美术资源，路径散在 ui/Icons 里，
# 引用它们等于把模组绑在别人的资源改名上；自研的图落在 图标\*.png，随模组一起走。
# 尺寸 256x256：游戏页签会把图缩到 32 上下，画大了缩下来比画 32 再放大清楚得多。
# 字体用雅黑粗体，只写一个字；写两个字在 32 像素上会糊成一团。

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$根 = Split-Path -Parent $PSScriptRoot
$目录 = Join-Path $根 '图标'
New-Item -ItemType Directory -Force -Path $目录 | Out-Null

$底 = [System.Drawing.Color]::FromArgb(255, 26, 38, 52)
$边 = [System.Drawing.Color]::FromArgb(255, 200, 169, 106)
$字 = [System.Drawing.Color]::FromArgb(255, 236, 214, 160)

function 画图 {
    param([string]$文件, [string]$文字, [int]$字号)

    $图 = New-Object System.Drawing.Bitmap 256, 256
    $g = [System.Drawing.Graphics]::FromImage($图)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)

    $路径 = New-Object System.Drawing.Drawing2D.GraphicsPath
    $半径 = 34
    $方 = New-Object System.Drawing.Rectangle 8, 8, 240, 240
    $路径.AddArc($方.X, $方.Y, $半径, $半径, 180, 90)
    $路径.AddArc($方.Right - $半径, $方.Y, $半径, $半径, 270, 90)
    $路径.AddArc($方.Right - $半径, $方.Bottom - $半径, $半径, $半径, 0, 90)
    $路径.AddArc($方.X, $方.Bottom - $半径, $半径, $半径, 90, 90)
    $路径.CloseFigure()

    $刷 = New-Object System.Drawing.Drawing2D.LinearGradientBrush $方, $底, ([System.Drawing.Color]::FromArgb(255, 14, 22, 32)), 90
    $g.FillPath($刷, $路径)
    $笔边 = New-Object System.Drawing.Pen $边, 4
    $g.DrawPath($笔边, $路径)

    $字体 = New-Object System.Drawing.Font 'Microsoft YaHei', $字号, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
    $格式 = New-Object System.Drawing.StringFormat
    $格式.Alignment = [System.Drawing.StringAlignment]::Center
    $格式.LineAlignment = [System.Drawing.StringAlignment]::Center
    $框 = New-Object System.Drawing.RectangleF 0, 0, 256, 256
    $刷字 = New-Object System.Drawing.SolidBrush $字
    $g.DrawString($文字, $字体, $刷字, $框, $格式)

    $g.Dispose()
    $图.Save($文件, [System.Drawing.Imaging.ImageFormat]::Png)
    $图.Dispose()
}

画图 (Join-Path $目录 '页签.png') '氏' 132
画图 (Join-Path $目录 '钮_立族.png') '立' 120
画图 (Join-Path $目录 '钮_续辈.png') '辈' 120
画图 (Join-Path $目录 '钮_下一族.png') '次' 120
画图 (Join-Path $目录 '钮_还原.png') '还' 120

Get-ChildItem $目录 -Filter *.png | ForEach-Object { '{0}  {1:N0} 字节' -f $_.Name, $_.Length }

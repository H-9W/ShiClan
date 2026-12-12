# 氏族模组 · 自绘图标（256×256 透明底图章）
# 用法：pwsh -File 工具\画图标.ps1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$根 = Split-Path -Parent $PSScriptRoot
$目录 = Join-Path $根 '图标'
if (-not (Test-Path $目录)) { New-Item -ItemType Directory -Path $目录 -Force | Out-Null }

$字表 = [ordered]@{
    '页签'       = '族'
    '钮_立族'    = '立'
    '钮_续辈'    = '续'
    '钮_下一族'  = '下'
    '钮_还原'    = '还'
}

$青 = [System.Drawing.Color]::FromArgb(255, 111, 227, 208)
$底 = [System.Drawing.Color]::FromArgb(210, 30, 42, 58)

foreach ($名 in $字表.Keys) {
    $bmp = New-Object System.Drawing.Bitmap 256, 256
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $g.Clear([System.Drawing.Color]::Transparent)

    # 外环
    $笔 = New-Object System.Drawing.Pen $青, 12
    $g.DrawEllipse($笔, 14, 14, 228, 228)
    # 内底
    $刷底 = New-Object System.Drawing.SolidBrush $底
    $g.FillEllipse($刷底, 26, 26, 204, 204)
    # 顶部小弧点（图章感）
    $笔细 = New-Object System.Drawing.Pen $青, 4
    $g.DrawEllipse($笔细, 40, 40, 176, 176)

    # 主字
    $字体 = New-Object System.Drawing.Font 'Microsoft YaHei', 104, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
    $刷字 = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
    $fmt = New-Object System.Drawing.StringFormat
    $fmt.Alignment = [System.Drawing.StringAlignment]::Center
    $fmt.LineAlignment = [System.Drawing.StringAlignment]::Center
    $g.DrawString($字表[$名], $字体, $刷字, (New-Object System.Drawing.RectangleF 0, -6, 256, 256), $fmt)

    $路径 = Join-Path $目录 ($名 + '.png')
    $bmp.Save($路径, [System.Drawing.Imaging.ImageFormat]::Png)

    $字体.Dispose(); $刷字.Dispose(); $刷底.Dispose(); $笔.Dispose(); $笔细.Dispose(); $fmt.Dispose(); $g.Dispose(); $bmp.Dispose()
    Write-Output ("画好：" + $路径)
}
Get-ChildItem $目录 -Filter *.png | ForEach-Object { Write-Output ("  {0}  {1:N0} 字节" -f $_.Name, $_.Length) }

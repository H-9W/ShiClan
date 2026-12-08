$src = Get-Content -LiteralPath (Join-Path $PSScriptRoot '点一下.ps1') -Raw
if (-not ($src -match 'Drag')) { "点一下.ps1 里没有 Drag，先确认" }

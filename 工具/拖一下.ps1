# 拖拽注入：按下 → 分步移动 → 抬起。参数都是物理屏幕坐标。
# 用法：.\拖一下.ps1 -x1 700 -y1 330 -x2 820 -y2 400
param(
    [Parameter(Mandatory = $true)][int]$x1,
    [Parameter(Mandatory = $true)][int]$y1,
    [Parameter(Mandatory = $true)][int]$x2,
    [Parameter(Mandatory = $true)][int]$y2,
    [int]$步 = 12,
    [int]$每步毫秒 = 30
)

Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public class 拖 {
    [StructLayout(LayoutKind.Sequential)]
    public struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    public struct INPUT { public uint type; public MOUSEINPUT mi; }
    [DllImport("user32.dll")] public static extern uint SendInput(uint n, INPUT[] p, int cb);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    public static uint 做(int x, int y, uint 旗) {
        SetCursorPos(x, y);
        INPUT[] 一 = new INPUT[1];
        一[0].type = 0;
        一[0].mi.dx = 0;
        一[0].mi.dy = 0;
        一[0].mi.dwFlags = 旗;
        一[0].mi.time = 0;
        一[0].mi.dwExtraInfo = IntPtr.Zero;
        return SendInput(1, 一, Marshal.SizeOf(typeof(INPUT)));
    }
}
'@
"结构 $([System.Runtime.InteropServices.Marshal]::SizeOf([type]'拖+INPUT')) 字节"
$下 = [拖]::做($x1, $y1, 0x0002)
Start-Sleep -Milliseconds 120
"按下 $下"
for ($i = 1; $i -le $步; $i++) {
    $x = [int]($x1 + ($x2 - $x1) * $i / $步)
    $y = [int]($y1 + ($y2 - $y1) * $i / $步)
    [拖]::SetCursorPos($x, $y) | Out-Null
    Start-Sleep -Milliseconds $每步毫秒
}
$上 = [拖]::做($x2, $y2, 0x0004)
"抬起 $上 ｜ 终点 $x2,$y2"

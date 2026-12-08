# 在游戏窗口里按物理像素点一下（SendInput 绝对坐标；游戏不认 mouse_event 合成的点击）
# 用法： .\点一下.ps1 -x 946 -y 845 [-hold 60]
param(
    [Parameter(Mandatory = $true)][int]$x,
    [Parameter(Mandatory = $true)][int]$y,
    [int]$hold = 60
)

Add-Type -AssemblyName System.Windows.Forms
$src = @'
using System;
using System.Runtime.InteropServices;
public class SIClick {
    [StructLayout(LayoutKind.Sequential)]
    public struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    public struct INPUT { public uint type; public MOUSEINPUT mi; }
    [DllImport("user32.dll", SetLastError = true)] public static extern uint SendInput(uint n, INPUT[] p, int size);
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();

    static uint 发(int dx, int dy, uint flags)
    {
        INPUT[] a = new INPUT[1];
        a[0].type = 0;
        a[0].mi.dx = dx; a[0].mi.dy = dy; a[0].mi.mouseData = 0;
        a[0].mi.dwFlags = flags; a[0].mi.time = 0; a[0].mi.dwExtraInfo = IntPtr.Zero;
        return SendInput(1, a, Marshal.SizeOf(typeof(INPUT)));
    }

    // 返回每次发送的条数（0 = 被系统拒了），好让调用方知道到底发没发出去。
    public static string Click(int px, int py, int sw, int sh, int holdMs)
    {
        int dx = (int)Math.Round(px * 65535.0 / (sw - 1));
        int dy = (int)Math.Round(py * 65535.0 / (sh - 1));
        uint r1 = 发(dx, dy, 0x0001 | 0x8000);   // MOVE | ABSOLUTE
        System.Threading.Thread.Sleep(120);
        uint r2 = 发(dx, dy, 0x0002 | 0x8000);   // DOWN
        System.Threading.Thread.Sleep(holdMs);
        uint r3 = 发(dx, dy, 0x0004 | 0x8000);   // UP
        return "送出 " + r1 + "/" + r2 + "/" + r3 + " ｜ 结构 " + Marshal.SizeOf(typeof(INPUT)) + " 字节";
    }
}
'@
Add-Type -TypeDefinition $src -ErrorAction Stop
[SIClick]::SetProcessDPIAware() | Out-Null
$w = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Width
$h = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Height
$回 = [SIClick]::Click($x, $y, $w, $h, $hold)
"点击：物理 $x,$y ｜ 屏幕 $w x $h ｜ $回"

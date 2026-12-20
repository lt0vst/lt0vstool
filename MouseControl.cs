using System;
using System.Runtime.InteropServices;

namespace lt0vstool;

public static class MouseControl
{
    public static bool UseLegacyApi { get; set; }

    private const uint INPUT_MOUSE = 0;
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    private const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
    private const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
    private const uint MOUSEEVENTF_WHEEL = 0x0800;

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public nint dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public MOUSEINPUT mi;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetCursorPos(out POINT p);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint count, INPUT[] inputs, int size);

    [DllImport("user32.dll")]
    private static extern void mouse_event(uint flags, int dx, int dy, uint data, nint extra);

    public static (int X, int Y) GetPosition()
    {
        GetCursorPos(out var p);
        return (p.X, p.Y);
    }

    public static bool MoveTo(int x, int y) => SetCursorPos(x, y);

    public static void Click(int button)
    {
        var (down, up) = button switch
        {
            1 => (MOUSEEVENTF_RIGHTDOWN, MOUSEEVENTF_RIGHTUP),
            2 => (MOUSEEVENTF_MIDDLEDOWN, MOUSEEVENTF_MIDDLEUP),
            _ => (MOUSEEVENTF_LEFTDOWN, MOUSEEVENTF_LEFTUP)
        };

        Press(down);
        System.Threading.Thread.Sleep(60);
        Press(up);
    }

    public static void ClickAt(int x, int y)
    {
        SetCursorPos(x, y);
        System.Threading.Thread.Sleep(30);
        Click(0);
    }


    public static void Scroll(int delta)
    {
        if (UseLegacyApi)
        {
            mouse_event(MOUSEEVENTF_WHEEL, 0, 0, unchecked((uint)delta), nint.Zero);
            return;
        }

        Send(new INPUT { type = INPUT_MOUSE, mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_WHEEL, mouseData = unchecked((uint)delta) } });
    }

    private static void Press(uint flag)
    {
        if (UseLegacyApi)
        {
            mouse_event(flag, 0, 0, 0, nint.Zero);
            return;
        }

        Send(new INPUT { type = INPUT_MOUSE, mi = new MOUSEINPUT { dwFlags = flag } });
    }

    private static void Send(INPUT input)
    {
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }
}
using System.Runtime.InteropServices;

namespace lt0vstool;

internal delegate nint SubclassProc(nint hWnd, uint msg, nint wParam, nint lParam, uint uIdSubclass, nint dwRefData);

[StructLayout(LayoutKind.Sequential)]
internal struct POINT
{
    public int X;
    public int Y;
}

[StructLayout(LayoutKind.Sequential)]
internal struct MINMAXINFO
{
    public POINT ptReserved;
    public POINT ptMaxSize;
    public POINT ptMaxPosition;
    public POINT ptMinTrackSize;
    public POINT ptMaxTrackSize;
}

[StructLayout(LayoutKind.Sequential)]
internal struct RECT
{
    public int Left;
    public int Top;
    public int Right;
    public int Bottom;
}

[StructLayout(LayoutKind.Sequential)]
internal struct MARGINS
{
    public int Left;
    public int Right;
    public int Top;
    public int Bottom;
}

internal static class NativeMethods
{
    internal const int GWL_STYLE = -16;
    internal const int GWLP_WNDPROC = -4;
    internal const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    internal const int DWMWCP_ROUND = 2;
    internal const long WS_CAPTION = 0x00C00000L;
    internal const long WS_POPUP = 0x80000000L;
    internal const long WS_THICKFRAME = 0x00040000L;
    internal const long WS_MINIMIZEBOX = 0x00020000L;
    internal const long WS_MAXIMIZEBOX = 0x00010000L;
    internal const long WS_SYSMENU = 0x00080000L;

    internal const int WM_GETMINMAXINFO = 0x0024;
    internal const int WM_SIZING = 0x0214;
    internal const int WM_SIZE = 0x0005;
    internal const int WM_NCCALCSIZE = 0x0083;
    internal const int WM_NCRBUTTONUP = 0x00A5;
    internal const int WM_CONTEXTMENU = 0x007B;

    internal const uint SWP_NOSIZE = 0x0001;
    internal const uint SWP_NOMOVE = 0x0002;
    internal const uint SWP_NOZORDER = 0x0004;
    internal const uint SWP_FRAMECHANGED = 0x0020;

    internal const int SW_MINIMIZE = 6;

    internal const int SC_MAXIMIZE = 0xF030;
    internal const int SC_RESTORE = 0xF120;
    internal const uint MF_BYCOMMAND = 0x00000000;
    internal const uint MF_GRAYED = 0x00000001;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern nint GetWindowLongPtr(nint hWnd, int nIndex);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern nint SetWindowLongPtr(nint hWnd, int nIndex, nint dwNewLong);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetWindowPos(
        nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool ShowWindow(nint hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    internal static extern nint GetSystemMenu(nint hWnd, bool bRevert);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool DeleteMenu(nint hMenu, int uPosition, uint uFlags);

    [DllImport("user32.dll")]
    internal static extern uint EnableMenuItem(nint hMenu, int uIDEnableItem, uint uEnable);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool DrawMenuBar(nint hWnd);

    [DllImport("dwmapi.dll")]
    internal static extern int DwmSetWindowAttribute(nint hWnd, int attribute, ref int value, int size);

    [DllImport("dwmapi.dll")]
    internal static extern int DwmExtendFrameIntoClientArea(nint hWnd, ref MARGINS margins);

    [DllImport("comctl32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetWindowSubclass(
        nint hWnd, SubclassProc pfnSubclass, uint uIdSubclass, nint dwRefData);

    [DllImport("comctl32.dll")]
    internal static extern nint DefSubclassProc(nint hWnd, uint msg, nint wParam, nint lParam);

    internal static void SetWindowCornerPreference(nint hWnd, int preference)
    {
        DwmSetWindowAttribute(hWnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
    }
}
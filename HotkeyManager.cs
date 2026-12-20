using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace lt0vstool;

public static class HotkeyManager
{
    public const uint MOD_ALT = 0x0001;
    public const uint MOD_CONTROL = 0x0002;
    public const uint MOD_SHIFT = 0x0004;
    public const uint MOD_WIN = 0x0008;

    private const int WM_HOTKEY = 0x0312;
    private const int BaseId = 0x4C00;

    private delegate nint WndProc(nint hWnd, uint msg, nint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WNDCLASSEX
    {
        public uint cbSize;
        public uint style;
        public WndProc lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public nint hInstance;
        public nint hIcon;
        public nint hCursor;
        public nint hbrBackground;
        public string lpszMenuName;
        public string lpszClassName;
        public nint hIconSm;
    }

    private static WndProc? _wndProc;

    private static nint _hwnd;

    private static int _nextId = 1;

    private static readonly Dictionary<string, int> ActionIds = new();

    private static readonly Dictionary<int, string> IdActions = new();

    public static event Action<string>? Triggered;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(nint hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(nint hWnd, int id);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern nint CreateWindowEx(
        uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle,
        int x, int y, int width, int height, nint hMenu, nint hInstance, nint lpParam);

    [DllImport("user32.dll")]
    private static extern nint DefWindowProc(nint hWnd, uint msg, nint wParam, nint lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern nint GetModuleHandle(string? lpModuleName);

    public static bool Register(string actionId, uint modifiers, uint virtualKey)
    {
        Unregister(actionId);

        if (virtualKey == 0)
        {
            return false;
        }

        EnsureWindow();
        if (_hwnd == 0)
        {
            return false;
        }

        var id = BaseId + _nextId++;
        if (!RegisterHotKey(_hwnd, id, modifiers, virtualKey))
        {
            return false;
        }

        ActionIds[actionId] = id;
        IdActions[id] = actionId;
        return true;
    }

    public static void Unregister(string actionId)
    {
        if (!ActionIds.TryGetValue(actionId, out var id))
        {
            return;
        }

        UnregisterHotKey(_hwnd, id);
        ActionIds.Remove(actionId);
        IdActions.Remove(id);
    }

    public static bool IsRegistered(string actionId) => ActionIds.ContainsKey(actionId);

    public static void RestoreAll()
    {
        foreach (var pair in HotkeyStore.All)
        {
            Register(pair.Key, pair.Value.Modifiers, pair.Value.Key);
        }
    }

    private static void EnsureWindow()
    {
        if (_hwnd != 0)
        {
            return;
        }

        _wndProc = WndProcImpl;

        var wc = new WNDCLASSEX
        {
            cbSize = (uint)Marshal.SizeOf<WNDCLASSEX>(),
            lpfnWndProc = _wndProc,
            lpszClassName = "lt0vstoolHotkeyWindow",
            hInstance = GetModuleHandle(null)
        };

        RegisterClassEx(ref wc);
        _hwnd = CreateWindowEx(0, wc.lpszClassName, string.Empty, 0, 0, 0, 0, 0, 0, 0, 0);
    }

    private static nint WndProcImpl(nint hWnd, uint msg, nint wParam, nint lParam)
    {
        if (msg == WM_HOTKEY)
        {
            var id = (int)wParam;
            if (IdActions.TryGetValue(id, out var actionId))
            {
                Triggered?.Invoke(actionId);
                return 0;
            }
        }

        return DefWindowProc(hWnd, msg, wParam, lParam);
    }
}


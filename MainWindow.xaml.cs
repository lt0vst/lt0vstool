using System;
using System.Collections.Generic;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using lt0vstool.Pages;

namespace lt0vstool;

public sealed partial class MainWindow : Window
{
    private const int WindowWidth = 1136;

    private const int WindowHeight = 740;

    private readonly SubclassProc _sizeLockProc;

    private nint _hwnd;

    private static nint GetHwnd(Window window) =>
        WinRT.Interop.WindowNative.GetWindowHandle(window);

    public MainWindow()
    {
        InitializeComponent();
        _sizeLockProc = OnSizeLockMessage;
        _hwnd = GetHwnd(this);
        App.SettingsRoot = RootGrid;
        HomeNavItem.Content = Loc.Get("Nav_Home.Content");
        ToolsNavItem.Content = Loc.Get("Nav_Tools.Content");
        SettingsNavItem.Content = Loc.Get("Nav_Settings.Content");
        AboutNavItem.Content = Loc.Get("Nav_About.Content");
        BuildCategoryBar();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        SetupFixedWindow();
        Activated += OnFirstActivated;
        RootGrid.RequestedTheme = App.CurrentTheme;
        ApplyTitleBarTheme();
        App.ThemeChanged = ApplyTitleBarTheme;
        NavFrame.Navigated += (_, _) => UpdateBackButton();
        NavigateIfNeeded(typeof(HomePage));
        NavFrame.BackStack.Clear();
        UpdateBackButton();
    }


    private readonly Dictionary<string, NavigationViewItem> _categoryItems = new();

    private static string CategoryGlyph(string category) => category switch
    {
        "全部" => "\uE8FD",
        "开发" => "\uE943",
        "系统" => "\uE770",
        "网络" => "\uE774",
        "办公" => "\uE7C3",
        "多媒体" => "\uE8B9",
        "安全" => "\uE72E",
        _ => "\uE7C1"
    };

    private void BuildCategoryBar()
    {
        var anchorIndex = NavView.MenuItems.IndexOf(CategoryAnchor);
        foreach (var name in ToolCatalog.Categories)
        {
            var item = new NavigationViewItem
            {
                Tag = "__cat__" + name,
                Content = Loc.CategoryName(AppSettings.LanguageIndex, name),
                Icon = new FontIcon { Glyph = CategoryGlyph(name) }
            };
            ToolTipService.SetToolTip(item, Loc.CategoryName(AppSettings.LanguageIndex, name));
            _categoryItems[name] = item;
            NavView.MenuItems.Insert(anchorIndex++, item);
        }

        SyncCategorySelection();
    }

    private void SyncCategorySelection()
    {
        foreach (var pair in _categoryItems)
        {
            pair.Value.IsSelected = pair.Key == AppSettings.SelectedCategory;
        }
    }

    private void OnFirstActivated(object sender, WindowActivatedEventArgs args)
    {
        Activated -= OnFirstActivated;
        AppWindow_SetBorderOnly();
        ApplyRoundedCorners();
        ApplyTitleBarTheme();
        LockWindowSize();
        DisableMaximize();
    }

    private void ApplyTitleBarTheme()
    {
        var titleBar = AppWindow.TitleBar;
        var theme = App.CurrentTheme;
        if (theme == ElementTheme.Default)
        {
            theme = Application.Current.RequestedTheme == ApplicationTheme.Dark
                ? ElementTheme.Dark
                : ElementTheme.Light;
        }

        var isDark = theme == ElementTheme.Dark;
        titleBar.PreferredTheme = isDark
            ? Microsoft.UI.Windowing.TitleBarTheme.Dark
            : Microsoft.UI.Windowing.TitleBarTheme.Light;

        var barColor = isDark
            ? Microsoft.UI.ColorHelper.FromArgb(255, 32, 32, 32)
            : Microsoft.UI.ColorHelper.FromArgb(255, 243, 243, 243);
        var fg = isDark
            ? Microsoft.UI.ColorHelper.FromArgb(255, 255, 255, 255)
            : Microsoft.UI.ColorHelper.FromArgb(255, 0, 0, 0);
        var fgInactive = isDark
            ? Microsoft.UI.ColorHelper.FromArgb(255, 140, 140, 140)
            : Microsoft.UI.ColorHelper.FromArgb(255, 120, 120, 120);
        var hover = isDark
            ? Microsoft.UI.ColorHelper.FromArgb(255, 60, 60, 60)
            : Microsoft.UI.ColorHelper.FromArgb(255, 225, 225, 225);
        var pressed = isDark
            ? Microsoft.UI.ColorHelper.FromArgb(255, 80, 80, 80)
            : Microsoft.UI.ColorHelper.FromArgb(255, 205, 205, 205);

        var useMica = App.UseMica && App.IsMicaSupported;

        titleBar.BackgroundColor = useMica
            ? Microsoft.UI.ColorHelper.FromArgb(0, 0, 0, 0)
            : barColor;
        titleBar.InactiveBackgroundColor = useMica
            ? Microsoft.UI.ColorHelper.FromArgb(0, 0, 0, 0)
            : barColor;
        titleBar.ButtonBackgroundColor = useMica
            ? Microsoft.UI.ColorHelper.FromArgb(0, 0, 0, 0)
            : barColor;
        titleBar.ButtonInactiveBackgroundColor = useMica
            ? Microsoft.UI.ColorHelper.FromArgb(0, 0, 0, 0)
            : barColor;
        titleBar.ButtonHoverBackgroundColor = hover;
        titleBar.ButtonHoverForegroundColor = fg;
        titleBar.ButtonPressedBackgroundColor = pressed;
        titleBar.ButtonPressedForegroundColor = fg;
        titleBar.ButtonForegroundColor = fg;
        titleBar.ButtonInactiveForegroundColor = fgInactive;

        if (RootGrid.Background is not null)
        {
            RootGrid.Background = App.PageBackgroundBrush();
        }

        TitleBarText.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(fg);
    }

    private void DisableMaximize()
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = true;
            presenter.IsResizable = true;
        }

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var menu = NativeMethods.GetSystemMenu(hwnd, false);
        if (menu != nint.Zero)
        {
            NativeMethods.DeleteMenu(menu, NativeMethods.SC_MAXIMIZE, NativeMethods.MF_BYCOMMAND);
            NativeMethods.DrawMenuBar(hwnd);
        }
    }

    private void LockWindowSize()
    {
        NativeMethods.SetWindowSubclass(_hwnd, _sizeLockProc, 1, 0);
    }

    private nint OnSizeLockMessage(nint hWnd, uint msg, nint wParam, nint lParam, uint uIdSubclass, nint dwRefData)
    {
        if (msg == NativeMethods.WM_NCRBUTTONUP && wParam.ToInt32() == 2)
        {
            return 0;
        }

        if (msg == NativeMethods.WM_CONTEXTMENU)
        {
            return 0;
        }

        if (msg == NativeMethods.WM_SIZING)
        {
            var rect = System.Runtime.InteropServices.Marshal.PtrToStructure<RECT>(lParam);
            var origin = AppWindow.Position;
            rect.Left = origin.X;
            rect.Top = origin.Y;
            rect.Right = origin.X + WindowWidth;
            rect.Bottom = origin.Y + WindowHeight;
            System.Runtime.InteropServices.Marshal.StructureToPtr(rect, lParam, false);
        }

        return NativeMethods.DefSubclassProc(hWnd, msg, wParam, lParam);
    }

    private void SetupFixedWindow()
    {
        AppWindow.Resize(new Windows.Graphics.SizeInt32(WindowWidth, WindowHeight));

        var area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
        AppWindow.Move(new Windows.Graphics.PointInt32(
            area.X + (area.Width - AppWindow.Size.Width) / 2,
            area.Y + (area.Height - AppWindow.Size.Height) / 2));

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = true;
            presenter.IsResizable = true;
        }

        AppWindow_SetBorderOnly();
        ApplyRoundedCorners();
    }

    private void ApplyRoundedCorners()
    {
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        NativeMethods.SetWindowCornerPreference(hwnd, NativeMethods.DWMWCP_ROUND);
    }

    private void AppWindow_SetBorderOnly()
    {
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var style = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_STYLE);
        var newStyle = (style | (nint)(NativeMethods.WS_CAPTION | NativeMethods.WS_SYSMENU | NativeMethods.WS_THICKFRAME)) &
                       ~(nint)NativeMethods.WS_MAXIMIZEBOX;
        NativeMethods.SetWindowLongPtr(hwnd, NativeMethods.GWL_STYLE, newStyle);
        NativeMethods.SetWindowPos(
            hwnd, nint.Zero, 0, 0, 0, 0,
            NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOZORDER | NativeMethods.SWP_FRAMECHANGED);
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item)
        {
            return;
        }

        if (item.Tag is string catTag && catTag.StartsWith("__cat__"))
        {
            SelectCategory(catTag["__cat__".Length..]);
            SyncCategorySelection();
            UpdateBackButton();
            return;
        }

        switch (item.Tag)
        {
            case "home":
                NavigateIfNeeded(typeof(HomePage));
                break;
            case "tools":
                if (NavFrame.Content is ToolsPage)
                {
                    OnToolsNavigated(NavFrame, null!);
                }
                else
                {
                    NavFrame.Navigated += OnToolsNavigated;
                    NavFrame.Navigate(typeof(ToolsPage));
                }
                break;
            case "settings":
                NavigateIfNeeded(typeof(SettingsPage));
                break;
            case "about":
                NavigateIfNeeded(typeof(AboutPage));
                break;
        }

        UpdateBackButton();
    }

    private void NavigateIfNeeded(Type page)
    {
        if (NavFrame.CurrentSourcePageType != page)
        {
            NavFrame.Navigate(page);
        }
    }

    private void OnToolsNavigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        NavFrame.Navigated -= OnToolsNavigated;
        if (NavFrame.Content is ToolsPage tools)
        {
            tools.ApplyCategory(AppSettings.SelectedCategory);
        }
    }

    public void SelectCategory(string category)
    {
        AppSettings.SelectedCategory = category;
        SyncCategorySelection();
        if (NavFrame.Content is ToolsPage tools)
        {
            tools.ApplyCategory(category);
            return;
        }

        void OnNavigated(object s, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            NavFrame.Navigated -= OnNavigated;
            if (NavFrame.Content is ToolsPage t)
            {
                t.ApplyCategory(category);
            }
        }

        NavFrame.Navigated += OnNavigated;
        NavFrame.Navigate(typeof(ToolsPage));
    }

    public void NavigateTo(string tag)
    {
        switch (tag)
        {
            case "home":
                NavFrame.Navigate(typeof(HomePage));
                break;
            case "tools":
                NavFrame.Navigate(typeof(ToolsPage));
                break;
            case "settings":
                NavFrame.Navigate(typeof(SettingsPage));
                break;
            case "about":
                NavFrame.Navigate(typeof(AboutPage));
                break;
        }

        UpdateBackButton();
    }

    private void NavView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
    {
        if (NavFrame.CanGoBack)
        {
            NavFrame.GoBack();
            UpdateBackButton();
        }
    }

    private void UpdateBackButton()
    {
        NavView.IsBackEnabled = NavFrame.CanGoBack;
    }
}
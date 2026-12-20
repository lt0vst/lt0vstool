using System;
using System.Threading.Tasks;
using lt0vstool.Pages;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace lt0vstool;

public partial class App : Application
{
    private MainWindow? _window;

    public static Window? _mainWindow;

    public static Panel? SettingsRoot { get; set; }

    public static bool UseMica { get; internal set; } = true;

    public static ElementTheme CurrentTheme { get; set; } = ElementTheme.Default;

    public static Action? ThemeChanged { get; set; }

    public App()
    {
        InitializeComponent();
        AppSettings.Load();
        MouseControl.UseLegacyApi = AppSettings.UseLegacyMouseApi;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        UseMica = AppSettings.UseMica;
        CurrentTheme = AppSettings.ThemeIndex switch
        {
            1 => ElementTheme.Light,
            2 => ElementTheme.Dark,
            _ => ElementTheme.Default
        };

        _window = new MainWindow();
        _mainWindow = _window;
        ApplyBackdrop(UseMica);
        _window.Activate();

        HotkeyStore.Load();
        HotkeyManager.Triggered += Pages.ToolDetailPage.TriggerHotkey;
        HotkeyManager.RestoreAll();

        if (AppSettings.AutoCheckUpdate)
        {
            _ = CheckForUpdatesAsync();
        }
    }

    private static async Task CheckForUpdatesAsync()
    {
        var release = await UpdateChecker.CheckAsync();
        if (release is null || _mainWindow?.Content is not FrameworkElement root)
        {
            return;
        }

        var open = new HyperlinkButton
        {
            Content = Loc.Get("Update_Open"),
            NavigateUri = new Uri(release.HtmlUrl ?? "https://github.com/lt0vst/lt0vstool/releases")
        };
        var dialog = new ContentDialog
        {
            XamlRoot = root.XamlRoot,
            Title = Loc.Get("Update_Title"),
            Content = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new TextBlock { Text = Loc.Format(AppSettings.LanguageIndex, "Update_Version", release.TagName ?? string.Empty) },
                    open
                }
            },
            CloseButtonText = Loc.Get("Update_Later"),
            DefaultButton = ContentDialogButton.Close
        };
        await dialog.ShowAsync();
    }

    public static bool IsMicaSupported => MicaController.IsSupported();

    public static void Restart()
    {
        var path = System.Environment.ProcessPath;
        if (path is not null)
        {
            System.Diagnostics.Process.Start(path);
        }

        Environment.Exit(0);
    }

    public static void ApplyBackdrop(bool enabled)
    {
        if (_mainWindow is null)
        {
            return;
        }

        var supported = MicaController.IsSupported();
        if (enabled && supported)
        {
            _mainWindow.SystemBackdrop = new MicaBackdrop { Kind = MicaKind.Base };
        }
        else
        {
            _mainWindow.SystemBackdrop = null;
        }

        if (_mainWindow.Content is Panel root)
        {
            root.Background = enabled && supported ? null : PageBackgroundBrush();
        }
    }

    public static Brush PageBackgroundBrush()
    {
        var isDark = CurrentTheme == ElementTheme.Dark
            || (CurrentTheme == ElementTheme.Default && Application.Current.RequestedTheme == ApplicationTheme.Dark);
        var color = isDark
            ? Windows.UI.Color.FromArgb(255, 32, 32, 32)
            : Windows.UI.Color.FromArgb(255, 243, 243, 243);
        return new SolidColorBrush(color);
    }
}
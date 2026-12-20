using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace lt0vstool.Pages;

public sealed partial class SettingsPage : Page
{
    private bool _initializing = true;

    public SettingsPage()
    {
        InitializeComponent();
        Localize();
        LanguageComboBox.SelectedIndex = AppSettings.LanguageIndex switch
        {
            1 => 1,
            2 => 2,
            _ => 0
        };
        ThemeComboBox.SelectedIndex = AppSettings.ThemeIndex switch
        {
            1 => 1,
            2 => 2,
            _ => 0
        };
        AutoUpdateSwitch.IsOn = AppSettings.AutoCheckUpdate;
        AutoUpdateStateText.Text = StateText(AutoUpdateSwitch.IsOn);
        var micaSupported = App.IsMicaSupported;
        MicaSwitch.IsOn = micaSupported && App.UseMica;
        MicaSwitch.IsEnabled = micaSupported;
        MicaStateText.Text = StateText(MicaSwitch.IsOn);
        MicaWarningIcon.Visibility = micaSupported ? Visibility.Collapsed : Visibility.Visible;
        if (!micaSupported)
        {
            MicaDescription.Text = Loc.Get("Settings_Mica_Unsupported.Text");
        }

        Loaded += (_, _) =>
        {
            DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
            {
                LanguageComboBox.SelectedIndex = AppSettings.LanguageIndex switch
                {
                    1 => 1,
                    2 => 2,
                    _ => 0
                };
                ThemeComboBox.SelectedIndex = AppSettings.ThemeIndex switch
                {
                    1 => 1,
                    2 => 2,
                    _ => 0
                };
                _initializing = false;
            });
        };
    }

    private static string StateText(bool on) =>
        Loc.Get(on ? "Settings_State_On" : "Settings_State_Off");

    private void Localize()
    {
        PageTitle.Text = Loc.Get("Settings_Title.Text");
        LanguageTitleText.Text = Loc.Get("Settings_Language_Title.Text");
        LanguageDescText.Text = Loc.Get("Settings_Language_Description.Text");
        LangFollowItem.Content = Loc.Get("Settings_Language_Follow.Content");
        LangChineseItem.Content = Loc.Get("Settings_Language_Chinese.Content");
        LangEnglishItem.Content = Loc.Get("Settings_Language_English.Content");
        ThemeTitleText.Text = Loc.Get("Settings_Theme_Title.Text");
        ThemeDescText.Text = Loc.Get("Settings_Theme_Description.Text");
        ThemeFollowItem.Content = Loc.Get("Settings_Theme_Follow.Content");
        ThemeLightItem.Content = Loc.Get("Settings_Theme_Light.Content");
        ThemeDarkItem.Content = Loc.Get("Settings_Theme_Dark.Content");
        MicaTitleText.Text = Loc.Get("Settings_Mica_Title.Text");
        MicaDescription.Text = Loc.Get("Settings_Mica_Description.Text");
        UpdateTitleText.Text = Loc.Get("Settings_Update_Title.Text");
        UpdateDescText.Text = Loc.Get("Settings_Update_Description.Text");
    }

    private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing)
        {
            return;
        }

        var index = LanguageComboBox.SelectedIndex;
        if (index < 0)
        {
            return;
        }

        if (index == AppSettings.LanguageIndex)
        {
            return;
        }

        AppSettings.LanguageIndex = index;
        AppSettings.Save();
        App.Restart();
    }

    private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || App.SettingsRoot is null)
        {
            return;
        }

        var index = ThemeComboBox.SelectedIndex;
        if (index < 0)
        {
            return;
        }

        App.CurrentTheme = index switch
        {
            1 => ElementTheme.Light,
            2 => ElementTheme.Dark,
            _ => ElementTheme.Default
        };
        App.SettingsRoot.RequestedTheme = App.CurrentTheme;
        App.ThemeChanged?.Invoke();
        AppSettings.ThemeIndex = index;
        AppSettings.Save();
    }

    private void MicaSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        MicaStateText.Text = StateText(MicaSwitch.IsOn);
        if (_initializing)
        {
            return;
        }

        App.UseMica = MicaSwitch.IsOn;
        AppSettings.UseMica = MicaSwitch.IsOn;
        AppSettings.Save();
        App.ApplyBackdrop(MicaSwitch.IsOn);
        App.ThemeChanged?.Invoke();
    }

    private void AutoUpdateSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        AutoUpdateStateText.Text = StateText(AutoUpdateSwitch.IsOn);
        if (_initializing)
        {
            return;
        }

        AppSettings.AutoCheckUpdate = AutoUpdateSwitch.IsOn;
        AppSettings.Save();
    }
}
using System;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace lt0vstool.Pages;

public sealed class CategoryCard
{
    public string Key { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Glyph { get; init; } = string.Empty;
    public string Count { get; init; } = string.Empty;
}

public sealed partial class HomePage : Page
{
    private DispatcherQueueTimer? _autoScrollTimer;
    private double _offset;
    private double _period;

    public HomePage()
    {
        InitializeComponent();
        GreetingSubText.Text = Loc.Get("Home_GreetingSub.Text");
        BrowseTitle.Text = Loc.Get("Home_Browse_Title");
        BrowseDesc.Text = Loc.Get("Home_Browse_Desc");
        SettingsTitle.Text = Loc.Get("Home_Settings_Title");
        SettingsDesc.Text = Loc.Get("Home_Settings_Desc");
        AboutTitle.Text = Loc.Get("Home_About_Title");
        AboutDesc.Text = Loc.Get("Home_About_Desc");
        SectionTitle.Text = Loc.Get("Home_Featured_Title");
        CategoryTitle.Text = Loc.Get("Home_Categories_Title");
        UpdateGreeting();
        FeaturedRepeater.ItemsSource = ToolCatalog.Featured;
        FeaturedRepeater2.ItemsSource = ToolCatalog.Featured;
        CategoryRepeater.ItemsSource = BuildCategories();
        Loaded += (_, _) => StartAutoScroll();
        Unloaded += (_, _) => _autoScrollTimer?.Stop();
    }

    private void StartAutoScroll()
    {
        var first = FeaturedRepeater;
        var second = FeaturedRepeater2;
        first.UpdateLayout();

        Canvas.SetLeft(first, 0);
        Canvas.SetTop(first, 0);
        Canvas.SetLeft(second, first.ActualWidth + 8);
        Canvas.SetTop(second, 0);

        if (first.ActualHeight > 0)
        {
            FeaturedHost.Height = first.ActualHeight;
        }

        _period = first.ActualWidth + 8;
        if (_period <= 0)
        {
            _period = ToolCatalog.Featured.Length * 184.0;
        }

        FeaturedHost.SizeChanged += (_, e) =>
        {
            FeaturedHost.Clip = new RectangleGeometry
            {
                Rect = new Windows.Foundation.Rect(0, 0, e.NewSize.Width, e.NewSize.Height)
            };
        };

        _autoScrollTimer = DispatcherQueue.CreateTimer();
        _autoScrollTimer.Interval = TimeSpan.FromMilliseconds(16);
        _autoScrollTimer.Tick += (_, _) =>
        {
            _offset -= 0.7;
            if (_offset <= -_period)
            {
                _offset += _period;
            }

            FeaturedTransform.X = _offset;
        };
        _autoScrollTimer.Start();
    }

    private void FeaturedScroll_PointerEntered(object sender, PointerRoutedEventArgs e) => _autoScrollTimer?.Stop();

    private void FeaturedScroll_PointerExited(object sender, PointerRoutedEventArgs e) => _autoScrollTimer?.Start();

    private void UpdateGreeting()
    {
        var user = Environment.UserName;
        var greeting = Loc.Get(TimeGreetingKey());
        GreetingText.Text = string.Format(Loc.Get("Home_Greeting_Format"), user, greeting);
    }

    private static string TimeGreetingKey()
    {
        var hour = DateTime.Now.Hour;
        if (hour >= 5 && hour < 12)
        {
            return "Home_Greeting_Morning";
        }

        if (hour >= 12 && hour < 18)
        {
            return "Home_Greeting_Afternoon";
        }

        if (hour >= 18 && hour < 23)
        {
            return "Home_Greeting_Evening";
        }

        return "Home_Greeting_Night";
    }

    private static System.Collections.Generic.List<CategoryCard> BuildCategories()
    {
        var list = new System.Collections.Generic.List<CategoryCard>();
        foreach (var name in ToolCatalog.Categories)
        {
            if (name == "全部")
            {
                continue;
            }

            list.Add(new CategoryCard
            {
                Key = name,
                Name = Loc.CategoryName(AppSettings.LanguageIndex, name),
                Glyph = ToolCatalog.IconFor(name),
                Count = string.Format(Loc.Get("Home_Category_Count_Format"), ToolCatalog.CountIn(name))
            });
        }

        return list;
    }

    private static MainWindow? Host => App._mainWindow as MainWindow;

    private void BrowseCard_Click(object sender, RoutedEventArgs e) => Host?.NavigateTo("tools");

    private void SettingsCard_Click(object sender, RoutedEventArgs e) => Host?.NavigateTo("settings");

    private void AboutCard_Click(object sender, RoutedEventArgs e) => Host?.NavigateTo("about");

    private void FeaturedCard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ToolItem tool })
        {
            Frame.Navigate(
                typeof(ToolDetailPage),
                tool,
                new Microsoft.UI.Xaml.Media.Animation.DrillInNavigationTransitionInfo());
        }
    }

    private void CategoryCard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: CategoryCard card })
        {
            Host?.SelectCategory(card.Key);
        }
    }
}
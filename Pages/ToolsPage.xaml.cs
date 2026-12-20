using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace lt0vstool.Pages;

public sealed partial class ToolsPage : Page
{
    private readonly ObservableCollection<ToolItem> _visible = new();
    private string _query = string.Empty;

    public ToolsPage()
    {
        InitializeComponent();
        SearchBox.PlaceholderText = Loc.Get("Home_Search.PlaceholderText");
        EmptyText.Text = Loc.Get("Home_Empty.Text");
        ToolRepeater.ItemsSource = _visible;
        ApplyCategory(AppSettings.SelectedCategory);
    }

    public void ApplyCategory(string category)
    {
        var query = _query.ToLowerInvariant();
        _visible.Clear();
        foreach (var tool in ToolCatalog.All)
        {
            var matchCategory = category == "全部" || tool.CategoryKey == category;
            var matchQuery = query.Length == 0
                || tool.Name.ToLowerInvariant().Contains(query)
                || tool.Description.ToLowerInvariant().Contains(query);
            if (matchCategory && matchQuery)
            {
                _visible.Add(tool);
            }
        }

        TitleText.Text = Loc.CategoryName(AppSettings.LanguageIndex, category);
        CountText.Text = string.Format(Loc.Get("Tools_Count_Format"), _visible.Count);
        EmptyText.Visibility = _visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
        {
            _query = sender.Text;
            ApplyCategory(AppSettings.SelectedCategory);
        }
    }

    private void ToolCard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ToolItem tool })
        {
            Frame.Navigate(
                typeof(ToolDetailPage),
                tool,
                new DrillInNavigationTransitionInfo());
        }
    }
}
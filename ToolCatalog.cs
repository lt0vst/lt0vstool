using System.Linq;

namespace lt0vstool;

public sealed class ToolItem
{
    public string NameKey { get; init; } = string.Empty;
    public string DescriptionKey { get; init; } = string.Empty;
    public string CategoryKey { get; init; } = string.Empty;
    public string Name => Loc.Get(AppSettings.LanguageIndex, NameKey);
    public string Description => Loc.Get(AppSettings.LanguageIndex, DescriptionKey);
    public string Category => Loc.CategoryName(AppSettings.LanguageIndex, CategoryKey);
}

public static class ToolCatalog
{
    public static string[] Categories { get; } = new[]
    {
        "全部", "开发", "办公", "多媒体", "安全", "其他", "系统"
    };

    public static ToolItem[] All { get; } = new[]
    {
        new ToolItem { NameKey = "Tool_Json_Name", DescriptionKey = "Tool_Json_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Base64_Name", DescriptionKey = "Tool_Base64_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Timestamp_Name", DescriptionKey = "Tool_Timestamp_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Regex_Name", DescriptionKey = "Tool_Regex_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Url_Name", DescriptionKey = "Tool_Url_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Uuid_Name", DescriptionKey = "Tool_Uuid_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Case_Name", DescriptionKey = "Tool_Case_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Password_Name", DescriptionKey = "Tool_Password_Desc", CategoryKey = "安全" },
        new ToolItem { NameKey = "Tool_Hash_Name", DescriptionKey = "Tool_Hash_Desc", CategoryKey = "安全" },
        new ToolItem { NameKey = "Tool_Encoding_Name", DescriptionKey = "Tool_Encoding_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_TextDiff_Name", DescriptionKey = "Tool_TextDiff_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_WordCount_Name", DescriptionKey = "Tool_WordCount_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_Color_Name", DescriptionKey = "Tool_Color_Desc", CategoryKey = "多媒体" },
        new ToolItem { NameKey = "Tool_UnitConvert_Name", DescriptionKey = "Tool_UnitConvert_Desc", CategoryKey = "其他" },
        new ToolItem { NameKey = "Tool_Random_Name", DescriptionKey = "Tool_Random_Desc", CategoryKey = "其他" },
        new ToolItem { NameKey = "Tool_SystemInfo_Name", DescriptionKey = "Tool_SystemInfo_Desc", CategoryKey = "系统" },
        new ToolItem { NameKey = "Tool_Cron_Name", DescriptionKey = "Tool_Cron_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_SqlFormat_Name", DescriptionKey = "Tool_SqlFormat_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Escape_Name", DescriptionKey = "Tool_Escape_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_Strength_Name", DescriptionKey = "Tool_Strength_Desc", CategoryKey = "安全" },
        new ToolItem { NameKey = "Tool_LineNumber_Name", DescriptionKey = "Tool_LineNumber_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_DateCalc_Name", DescriptionKey = "Tool_DateCalc_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_SortText_Name", DescriptionKey = "Tool_SortText_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_Dedup_Name", DescriptionKey = "Tool_Dedup_Desc", CategoryKey = "办公" },
        new ToolItem { NameKey = "Tool_SizeConvert_Name", DescriptionKey = "Tool_SizeConvert_Desc", CategoryKey = "多媒体" },
        new ToolItem { NameKey = "Tool_SpeedConvert_Name", DescriptionKey = "Tool_SpeedConvert_Desc", CategoryKey = "其他" },
        new ToolItem { NameKey = "Tool_TimeLength_Name", DescriptionKey = "Tool_TimeLength_Desc", CategoryKey = "其他" },
        new ToolItem { NameKey = "Tool_Bmi_Name", DescriptionKey = "Tool_Bmi_Desc", CategoryKey = "其他" },
        new ToolItem { NameKey = "Tool_Roman_Name", DescriptionKey = "Tool_Roman_Desc", CategoryKey = "其他" },
        new ToolItem { NameKey = "Tool_NumberBase_Name", DescriptionKey = "Tool_NumberBase_Desc", CategoryKey = "开发" },
        new ToolItem { NameKey = "Tool_EnvPath_Name", DescriptionKey = "Tool_EnvPath_Desc", CategoryKey = "系统" },
        new ToolItem { NameKey = "Tool_Mouse_Name", DescriptionKey = "Tool_Mouse_Desc", CategoryKey = "系统" },
        new ToolItem { NameKey = "Tool_HiddenPanels_Name", DescriptionKey = "Tool_HiddenPanels_Desc", CategoryKey = "系统" },
    };

    public static ToolItem[] Featured { get; } = new[]
    {
        All[0], All[1], All[3], All[8], All[12], All[13]
    };

    public static int CountIn(string category) => category == "全部"
        ? All.Length
        : All.Count(t => t.CategoryKey == category);

    public static string IconFor(string category) => category switch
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
}
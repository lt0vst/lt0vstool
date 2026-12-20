using System;
using System.IO;
using System.Text.Json;

namespace lt0vstool;

internal static class AppSettings
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "lt0vstool",
        "settings.json");

    public static bool UseMica { get; set; } = true;

    public static bool AutoCheckUpdate { get; set; } = true;

    public static int ThemeIndex { get; set; }

    public static int LanguageIndex { get; set; }

    public static bool UseLegacyMouseApi { get; set; }

    public static int MouseHotkeyModifiers { get; set; }

    public static int MouseHotkeyKey { get; set; }

    public static string SelectedCategory { get; set; } = "全部";

    public static void Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return;
            }

            var data = JsonSerializer.Deserialize<Model>(File.ReadAllText(FilePath));
            if (data is null)
            {
                return;
            }

            UseMica = data.UseMica;
            AutoCheckUpdate = data.AutoCheckUpdate;
            ThemeIndex = data.ThemeIndex;
            LanguageIndex = data.LanguageIndex;
            UseLegacyMouseApi = data.UseLegacyMouseApi;
            MouseHotkeyModifiers = data.MouseHotkeyModifiers;
            MouseHotkeyKey = data.MouseHotkeyKey;
        }
        catch
        {
        }
    }

    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(new Model
            {
                UseMica = UseMica,
                AutoCheckUpdate = AutoCheckUpdate,
                ThemeIndex = ThemeIndex,
                LanguageIndex = LanguageIndex,
                UseLegacyMouseApi = UseLegacyMouseApi,
                MouseHotkeyModifiers = MouseHotkeyModifiers,
                MouseHotkeyKey = MouseHotkeyKey
            }));
        }
        catch
        {
        }
    }

    private sealed class Model
    {
        public bool UseMica { get; set; } = true;

        public bool AutoCheckUpdate { get; set; } = true;

        public int ThemeIndex { get; set; }

        public int LanguageIndex { get; set; }

        public bool UseLegacyMouseApi { get; set; }

        public int MouseHotkeyModifiers { get; set; }

        public int MouseHotkeyKey { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace lt0vstool;

public static class HotkeyStore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "lt0vstool",
        "hotkeys.json");

    private static readonly Dictionary<string, (uint Modifiers, uint Key)> Entries = new();

    public static void Load()
    {
        Entries.Clear();
        try
        {
            if (!File.Exists(FilePath))
            {
                return;
            }

            var data = JsonSerializer.Deserialize<Dictionary<string, StoredHotkey>>(File.ReadAllText(FilePath));
            if (data is null)
            {
                return;
            }

            foreach (var pair in data)
            {
                Entries[pair.Key] = (pair.Value.Modifiers, pair.Value.Key);
            }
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
            var data = new Dictionary<string, StoredHotkey>();
            foreach (var pair in Entries)
            {
                data[pair.Key] = new StoredHotkey { Modifiers = pair.Value.Modifiers, Key = pair.Value.Key };
            }

            File.WriteAllText(FilePath, JsonSerializer.Serialize(data));
        }
        catch
        {
        }
    }

    public static (uint Modifiers, uint Key)? Get(string actionId) =>
        Entries.TryGetValue(actionId, out var value) ? value : null;

    public static void Set(string actionId, uint modifiers, uint key)
    {
        Entries[actionId] = (modifiers, key);
        Save();
    }

    public static void Remove(string actionId)
    {
        if (Entries.Remove(actionId))
        {
            Save();
        }
    }

    public static IReadOnlyDictionary<string, (uint Modifiers, uint Key)> All => Entries;

    private sealed class StoredHotkey
    {
        public uint Modifiers { get; set; }

        public uint Key { get; set; }
    }
}


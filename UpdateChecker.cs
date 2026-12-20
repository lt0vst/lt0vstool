using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace lt0vstool;

internal static class UpdateChecker
{
    private const string ApiUrl = "https://api.github.com/repos/lt0vst/lt0vstool/releases/latest";

    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(10),
        DefaultRequestHeaders =
        {
            { "User-Agent", "lt0vstool" },
            { "Accept", "application/vnd.github+json" }
        }
    };

    public static string CurrentVersion =>
        Assembly.GetExecutingAssembly().GetName().Version is { } v
            ? $"{v.Major}.{v.Minor}.{v.Build}"
            : "0.0.0";

    public static async Task<ReleaseInfo?> GetLatestAsync()
    {
        try
        {
            return await Client.GetFromJsonAsync<ReleaseInfo>(ApiUrl).ConfigureAwait(false);
        }
        catch
        {
            return null;
        }
    }

    public static async Task<ReleaseInfo?> CheckAsync()
    {
        var latest = await GetLatestAsync().ConfigureAwait(false);
        if (latest is null || string.IsNullOrEmpty(latest.TagName))
        {
            return null;
        }

        return IsNewer(latest.TagName, CurrentVersion) ? latest : null;
    }

    private static bool IsNewer(string tag, string current)
    {
        var remote = Normalize(tag);
        var local = Normalize(current);
        for (var i = 0; i < Math.Max(remote.Count, local.Count); i++)
        {
            var r = i < remote.Count ? remote[i] : 0;
            var l = i < local.Count ? local[i] : 0;
            if (r != l)
            {
                return r > l;
            }
        }

        return false;
    }

    private static List<int> Normalize(string value)
    {
        var list = new List<int>();
        foreach (var part in value.TrimStart('v', 'V').Split('.'))
        {
            var digits = new string(part.TakeWhile(char.IsDigit).ToArray());
            list.Add(digits.Length > 0 ? int.Parse(digits) : 0);
        }

        return list;
    }

    internal sealed class ReleaseInfo
    {
        [JsonPropertyName("tag_name")]
        public string? TagName { get; set; }

        [JsonPropertyName("html_url")]
        public string? HtmlUrl { get; set; }

        [JsonPropertyName("body")]
        public string? Body { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.ApplicationModel.DataTransfer;

namespace lt0vstool.Pages;

public sealed partial class ToolDetailPage : Page
{
    private ToolItem? _tool;

    private static readonly Dictionary<string, Action> HotkeyBindings = new();

    public static void TriggerHotkey(string actionId)
    {
        if (!HotkeyBindings.TryGetValue(actionId, out var action))
        {
            return;
        }

        var queue = App._mainWindow?.DispatcherQueue;
        if (queue is null)
        {
            return;
        }

        queue.TryEnqueue(() =>
        {
            if (HotkeyBindings.TryGetValue(actionId, out var current))
            {
                current();
            }
        });
    }

    public ToolDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is not ToolItem tool)
        {
            return;
        }

        _tool = tool;
        HotkeyBindings.Clear();
        TitleText.Text = tool.Name;
        DescText.Text = tool.Description;

        var panel = tool.NameKey switch
        {
            "Tool_Json_Name" => BuildJson(),
            "Tool_Base64_Name" => BuildBase64(),
            "Tool_Encoding_Name" => BuildEncoding(),
            "Tool_Timestamp_Name" => BuildTimestamp(),
            "Tool_Regex_Name" => BuildRegex(),
            "Tool_Url_Name" => BuildUrl(),
            "Tool_Uuid_Name" => BuildUuid(),
            "Tool_Case_Name" => BuildCaseConverter(),
            "Tool_Password_Name" => BuildPassword(),
            "Tool_Hash_Name" => BuildHash(),
            "Tool_TextDiff_Name" => BuildTextDiff(),
            "Tool_WordCount_Name" => BuildWordCount(),
            "Tool_Color_Name" => BuildColor(),
            "Tool_UnitConvert_Name" => BuildUnitConvert(),
            "Tool_Random_Name" => BuildRandom(),
            "Tool_SystemInfo_Name" => BuildSystemInfo(),
            "Tool_Cron_Name" => BuildCron(),
            "Tool_SqlFormat_Name" => BuildSqlFormat(),
            "Tool_Escape_Name" => BuildEscape(),
            "Tool_Strength_Name" => BuildPasswordStrength(),
            "Tool_LineNumber_Name" => BuildLineNumber(),
            "Tool_DateCalc_Name" => BuildDateCalc(),
            "Tool_SortText_Name" => BuildSortText(),
            "Tool_Dedup_Name" => BuildDedupe(),
            "Tool_SizeConvert_Name" => BuildImageSize(),
            "Tool_SpeedConvert_Name" => BuildSpeed(),
            "Tool_TimeLength_Name" => BuildDuration(),
            "Tool_Bmi_Name" => BuildBmi(),
            "Tool_Roman_Name" => BuildRoman(),
            "Tool_NumberBase_Name" => BuildNumberBase(),
            "Tool_EnvPath_Name" => BuildEnvPath(),
            "Tool_Mouse_Name" => BuildMouse(),
            "Tool_HiddenPanels_Name" => BuildHiddenPanels(),
            _ => BuildPlaceholder()
        };

        ContentHost.Children.Add(panel);
    }

    private static TextBox MakeBox(string header, string placeholder, bool multiline = true, string text = "")
    {
        return new TextBox
        {
            Header = header,
            PlaceholderText = placeholder,
            AcceptsReturn = multiline,
            TextWrapping = multiline ? TextWrapping.Wrap : TextWrapping.NoWrap,
            MinHeight = multiline ? 100 : 0,
            Text = text
        };
    }

    private static Button MakeButton(string text, RoutedEventHandler onClick)
    {
        var button = new Button
        {
            Content = text,
            Padding = new Thickness(16, 8, 16, 8)
        };
        button.Click += onClick;
        return button;
    }

    private FrameworkElement MakeActionText(string text, string actionId, RoutedEventHandler onClick)
    {
        return MakeButton(text, onClick);
    }


    private FrameworkElement MakeAction(string textKey, string actionId, RoutedEventHandler onClick)
    {
        return MakeButton(Loc.Get(textKey), onClick);
    }


    private static StackPanel MakeRow(params UIElement[] children)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8
        };
        foreach (var child in children)
        {
            row.Children.Add(child);
        }

        return row;
    }

    private static StackPanel MakeCard(params UIElement[] children)
    {
        var stack = new StackPanel { Spacing = 10 };
        foreach (var child in children)
        {
            stack.Children.Add(child);
        }

        return stack;
    }

    private static void Copy(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var package = new DataPackage();
        package.SetText(text);
        Clipboard.SetContent(package);
    }

    private FrameworkElement BuildPlaceholder()
    {
        var text = new TextBlock
        {
            Text = Loc.Get("Tool_Placeholder"),
            Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        };
        return MakeCard(text);
    }

    private FrameworkElement BuildJson()
    {
        var input = MakeBox(Loc.Get("ToolDetail_InputJson"), Loc.Get("ToolDetail_InputJsonPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_Output"), Loc.Get("ToolDetail_OutputJsonPlaceholder"));
        output.IsReadOnly = true;

        var format = MakeAction("ToolDetail_Format", "Json_Format", (_, _) =>
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(input.Text);
                var opts = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                output.Text = System.Text.Json.JsonSerializer.Serialize(doc.RootElement, opts);
            }
            catch (Exception ex)
            {
                output.Text = Loc.Get("ToolDetail_ParseFailed") + ex.Message;
            }
        });

        var compact = MakeAction("ToolDetail_Compress", "Json_Compress", (_, _) =>
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(input.Text);
                output.Text = System.Text.Json.JsonSerializer.Serialize(doc.RootElement);
            }
            catch (Exception ex)
            {
                output.Text = Loc.Get("ToolDetail_ParseFailed") + ex.Message;
            }
        });

        var copy = MakeAction("ToolDetail_Copy", "Copy_Json", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(format, compact, copy), output);
    }

    private FrameworkElement BuildBase64()
    {
        var input = MakeBox(Loc.Get("ToolDetail_InputText"), Loc.Get("ToolDetail_InputBase64Placeholder"));
        var output = MakeBox(Loc.Get("ToolDetail_Output"), Loc.Get("ToolDetail_OutputPlaceholder"));
        output.IsReadOnly = true;

        var encode = MakeAction("ToolDetail_Encode", "Base64_Encode", (_, _) =>
        {
            output.Text = Convert.ToBase64String(Encoding.UTF8.GetBytes(input.Text));
        });

        var decode = MakeAction("ToolDetail_Decode", "Base64_Decode", (_, _) =>
        {
            try
            {
                output.Text = Encoding.UTF8.GetString(Convert.FromBase64String(input.Text.Trim()));
            }
            catch
            {
                output.Text = Loc.Get("ToolDetail_DecodeInvalidBase64");
            }
        });

        var copy = MakeAction("ToolDetail_Copy", "Copy_Base64", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(encode, decode, copy), output);
    }

    private FrameworkElement BuildUrl()
    {
        var input = MakeBox(Loc.Get("ToolDetail_InputText"), Loc.Get("ToolDetail_UrlPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_Output"), Loc.Get("ToolDetail_OutputPlaceholder"));
        output.IsReadOnly = true;

        var encode = MakeAction("ToolDetail_UrlEncode", "Url_Encode", (_, _) => output.Text = Uri.EscapeDataString(input.Text));
        var decode = MakeAction("ToolDetail_UrlDecode", "Url_Decode", (_, _) =>
        {
            try
            {
                output.Text = Uri.UnescapeDataString(input.Text);
            }
            catch
            {
                output.Text = Loc.Get("ToolDetail_UrlFailed");
            }
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_Url", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(encode, decode, copy), output);
    }

    private FrameworkElement BuildEncoding()
    {
        var input = MakeBox(Loc.Get("ToolDetail_InputText"), Loc.Get("ToolDetail_UrlPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_Output"), Loc.Get("ToolDetail_OutputPlaceholder"));
        output.IsReadOnly = true;

        var html = MakeActionText("HTML", "Encoding_Html", (_, _) => output.Text = System.Net.WebUtility.HtmlEncode(input.Text));
        var htmlDecode = MakeActionText("HTML " + Loc.Get("ToolDetail_UrlDecode"), "Encoding_HtmlDecode", (_, _) => output.Text = System.Net.WebUtility.HtmlDecode(input.Text));
        var url = MakeActionText("URL " + Loc.Get("ToolDetail_UrlEncode"), "Encoding_UrlEncode", (_, _) => output.Text = Uri.EscapeDataString(input.Text));
        var urlDecode = MakeActionText("URL " + Loc.Get("ToolDetail_UrlDecode"), "Encoding_UrlDecode", (_, _) =>
        {
            try
            {
                output.Text = Uri.UnescapeDataString(input.Text);
            }
            catch
            {
                output.Text = Loc.Get("ToolDetail_UrlFailed");
            }
        });
        var base64 = MakeActionText("Base64 " + Loc.Get("ToolDetail_UrlEncode"), "Encoding_Base64", (_, _) => output.Text = Convert.ToBase64String(Encoding.UTF8.GetBytes(input.Text)));
        var copy = MakeAction("ToolDetail_Copy", "Copy_Encoding", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(html, htmlDecode, url, urlDecode, base64, copy), output);
    }


    private FrameworkElement BuildUuid()
    {
        var count = MakeBox(Loc.Get("ToolDetail_UuidCount"), "1", multiline: false, "1");
        var output = MakeBox(Loc.Get("ToolDetail_UuidOutput"), "");
        output.IsReadOnly = true;

        var generate = MakeAction("ToolDetail_Generate", "Uuid_Generate", (_, _) =>
        {
            if (!int.TryParse(count.Text.Trim(), out var n) || n < 1 || n > 100)
            {
                output.Text = Loc.Get("ToolDetail_InvalidCount");
                return;
            }

            var lines = new List<string>();
            for (var i = 0; i < n; i++)
            {
                lines.Add(Guid.NewGuid().ToString());
            }

            output.Text = string.Join('\n', lines);
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_Uuid", (_, _) => Copy(output.Text));

        return MakeCard(count, MakeRow(generate, copy), output);
    }

    private FrameworkElement BuildCaseConverter()
    {
        var input = MakeBox(Loc.Get("ToolDetail_CaseInput"), Loc.Get("ToolDetail_CasePlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_CaseOutput"), "");
        output.IsReadOnly = true;

        var upper = MakeAction("ToolDetail_CaseUpper", "Case_Upper", (_, _) => output.Text = input.Text.ToUpperInvariant());
        var lower = MakeAction("ToolDetail_CaseLower", "Case_Lower", (_, _) => output.Text = input.Text.ToLowerInvariant());
        var camel = MakeAction("ToolDetail_CaseCamel", "Case_Camel", (_, _) =>
        {
            var words = SplitWords(input.Text);
            output.Text = words.Length == 0
                ? string.Empty
                : words[0].ToLowerInvariant() + string.Concat(words.Skip(1).Select(Capitalize));
        });
        var pascal = MakeAction("ToolDetail_CasePascal", "Case_Pascal", (_, _) =>
        {
            var words = SplitWords(input.Text);
            output.Text = string.Concat(words.Select(Capitalize));
        });
        var snake = MakeAction("ToolDetail_CaseSnake", "Case_Snake", (_, _) =>
        {
            output.Text = string.Join('_', SplitWords(input.Text).Select(w => w.ToLowerInvariant()));
        });
        var kebab = MakeAction("ToolDetail_CaseKebab", "Case_Kebab", (_, _) =>
        {
            output.Text = string.Join('-', SplitWords(input.Text).Select(w => w.ToLowerInvariant()));
        });
        var title = MakeAction("ToolDetail_CaseTitle", "Case_Title", (_, _) =>
        {
            output.Text = string.Join(' ', SplitWords(input.Text).Select(Capitalize));
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_CaseConverter", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(upper, lower, camel, pascal, snake, kebab, title), MakeRow(copy), output);
    }

    private static string[] SplitWords(string text) =>
        text.Split(new[] { ' ', '\t', '\r', '\n', '_', '-', '.', '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);

    private static string Capitalize(string word) =>
        word.Length == 0 ? word : char.ToUpperInvariant(word[0]) + word.Substring(1).ToLowerInvariant();

    private FrameworkElement BuildPassword()
    {
        var length = MakeBox(Loc.Get("ToolDetail_PasswordLength"), "16", multiline: false, "16");
        var upperSwitch = new ToggleSwitch { Header = Loc.Get("ToolDetail_PasswordUpper"), IsOn = true };
        var lowerSwitch = new ToggleSwitch { Header = Loc.Get("ToolDetail_PasswordLower"), IsOn = true };
        var digitsSwitch = new ToggleSwitch { Header = Loc.Get("ToolDetail_PasswordDigits"), IsOn = true };
        var symbolsSwitch = new ToggleSwitch { Header = Loc.Get("ToolDetail_PasswordSymbols"), IsOn = true };

        var output = MakeBox(Loc.Get("ToolDetail_PasswordOutput"), "");
        output.IsReadOnly = true;

        var generate = MakeAction("ToolDetail_Generate", "Password_Generate", (_, _) =>
        {
            var charset = "";
            if (upperSwitch.IsOn) charset += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            if (lowerSwitch.IsOn) charset += "abcdefghijklmnopqrstuvwxyz";
            if (digitsSwitch.IsOn) charset += "0123456789";
            if (symbolsSwitch.IsOn) charset += "!@#$%^&*()-_=+[]{}<>?";

            if (charset.Length == 0)
            {
                output.Text = Loc.Get("ToolDetail_PasswordNoSet");
                return;
            }

            if (!int.TryParse(length.Text.Trim(), out var n) || n < 1 || n > 128)
            {
                output.Text = Loc.Get("ToolDetail_InvalidNumber");
                return;
            }

            var buffer = new byte[n];
            System.Security.Cryptography.RandomNumberGenerator.Fill(buffer);
            var builder = new StringBuilder(n);
            foreach (var b in buffer)
            {
                builder.Append(charset[b % charset.Length]);
            }

            output.Text = builder.ToString();
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_Password", (_, _) => Copy(output.Text));

        return MakeCard(length, upperSwitch, lowerSwitch, digitsSwitch, symbolsSwitch, MakeRow(generate, copy), output);
    }

    private FrameworkElement BuildTextDiff()
    {
        var left = MakeBox(Loc.Get("ToolDetail_DiffLeft"), Loc.Get("ToolDetail_DiffPlaceholder"));
        var right = MakeBox(Loc.Get("ToolDetail_DiffRight"), Loc.Get("ToolDetail_DiffPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_DiffOutput"), "");
        output.IsReadOnly = true;

        var compare = MakeAction("ToolDetail_DiffCompare", "TextDiff_Compare", (_, _) =>
        {
            var a = left.Text.Replace("\r\n", "\n").Split('\n');
            var b = right.Text.Replace("\r\n", "\n").Split('\n');
            var lines = new List<string>();
            var counter = 0;

            for (var i = 0; i < Math.Max(a.Length, b.Length); i++)
            {
                var la = i < a.Length ? a[i] : null;
                var lb = i < b.Length ? b[i] : null;
                if (la == lb) continue;

                counter++;
                if (la is not null) lines.Add($"- {Loc.Get("ToolDetail_DiffLine")} {i + 1} {Loc.Get("ToolDetail_DiffRemove")}: {la}");
                if (lb is not null) lines.Add($"+ {Loc.Get("ToolDetail_DiffLine")} {i + 1} {Loc.Get("ToolDetail_DiffAdd")}: {lb}");
            }

            output.Text = counter == 0
                ? Loc.Get("ToolDetail_DiffSame")
                : string.Join('\n', lines);
        });

        return MakeCard(left, right, MakeRow(compare), output);
    }

    private FrameworkElement BuildWordCount()
    {
        var input = MakeBox(Loc.Get("ToolDetail_WordInput"), Loc.Get("ToolDetail_WordPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_WordOutput"), "");
        output.IsReadOnly = true;

        void Recount()
        {
            var text = input.Text;
            var noSpace = new string(text.Where(c => !char.IsWhiteSpace(c)).ToArray());
            var words = text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            var lines = text.Length == 0 ? 0 : text.Replace("\r\n", "\n").Split('\n').Length;
            var paragraphs = text.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries).Length;

            output.Text = string.Join('\n', new[]
            {
                $"{Loc.Get("ToolDetail_WordChars")}: {text.Length}",
                $"{Loc.Get("ToolDetail_WordCharsNoSpace")}: {noSpace.Length}",
                $"{Loc.Get("ToolDetail_WordWords")}: {words}",
                $"{Loc.Get("ToolDetail_WordLines")}: {lines}",
                $"{Loc.Get("ToolDetail_WordParagraphs")}: {paragraphs}"
            });
        }

        input.TextChanged += (_, _) => Recount();

        return MakeCard(input, output);
    }


    private FrameworkElement BuildColor()
    {
        var input = MakeBox(Loc.Get("ToolDetail_ColorInput"), Loc.Get("ToolDetail_ColorPlaceholder"), multiline: false);
        var output = MakeBox(Loc.Get("ToolDetail_ColorOutput"), "");
        output.IsReadOnly = true;

        var convert = MakeAction("ToolDetail_ColorConvert", "Color_Convert", (_, _) =>
        {
            if (!TryParseColor(input.Text, out var r, out var g, out var b))
            {
                output.Text = Loc.Get("ToolDetail_ColorInvalid");
                return;
            }

            var hsl = RgbToHsl(r, g, b);
            output.Text = string.Join('\n', new[]
            {
                $"{Loc.Get("ToolDetail_ColorHex")}: #{r:X2}{g:X2}{b:X2}",
                $"{Loc.Get("ToolDetail_ColorRgb")}: rgb({r}, {g}, {b})",
                $"{Loc.Get("ToolDetail_ColorHsl")}: hsl({hsl.h}, {hsl.s}%, {hsl.l}%)"
            });
        });

        return MakeCard(input, MakeRow(convert), output);
    }

    private static bool TryParseColor(string text, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        text = text.Trim();
        if (text.StartsWith('#')) text = text.Substring(1);
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) text = text.Substring(2);

        if (text.Length == 3)
        {
            text = string.Concat(text.Select(c => new string(c, 2)));
        }

        if (text.Length == 6 && int.TryParse(text, System.Globalization.NumberStyles.HexNumber, null, out var hex))
        {
            r = (byte)((hex >> 16) & 0xFF);
            g = (byte)((hex >> 8) & 0xFF);
            b = (byte)(hex & 0xFF);
            return true;
        }

        var match = System.Text.RegularExpressions.Regex.Match(text, @"^rgb\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (match.Success)
        {
            r = (byte)Math.Clamp(int.Parse(match.Groups[1].Value), 0, 255);
            g = (byte)Math.Clamp(int.Parse(match.Groups[2].Value), 0, 255);
            b = (byte)Math.Clamp(int.Parse(match.Groups[3].Value), 0, 255);
            return true;
        }

        return false;
    }

    private static (int h, int s, int l) RgbToHsl(byte r, byte g, byte b)
    {
        var rf = r / 255.0;
        var gf = g / 255.0;
        var bf = b / 255.0;
        var max = Math.Max(rf, Math.Max(gf, bf));
        var min = Math.Min(rf, Math.Min(gf, bf));
        var delta = max - min;
        var lightness = (max + min) / 2.0;
        double hue;
        double saturation;

        if (delta == 0)
        {
            hue = 0.0;
            saturation = 0.0;
        }
        else
        {
            saturation = lightness > 0.5 ? delta / (2.0 - max - min) : delta / (max + min);
            if (max == rf) hue = (gf - bf) / delta + (gf < bf ? 6.0 : 0.0);
            else if (max == gf) hue = (bf - rf) / delta + 2.0;
            else hue = (rf - gf) / delta + 4.0;
            hue /= 6.0;
        }

        return ((int)Math.Round(hue * 360.0), (int)Math.Round(saturation * 100.0), (int)Math.Round(lightness * 100.0));
    }

    private FrameworkElement BuildRandom()
    {
        var min = MakeBox(Loc.Get("ToolDetail_RandomMin"), "1", multiline: false, "1");
        var max = MakeBox(Loc.Get("ToolDetail_RandomMax"), "100", multiline: false, "100");
        var count = MakeBox(Loc.Get("ToolDetail_RandomCount"), "1", multiline: false, "1");
        var output = MakeBox(Loc.Get("ToolDetail_RandomOutput"), "");
        output.IsReadOnly = true;

        var generate = MakeAction("ToolDetail_Generate", "Random_Generate", (_, _) =>
        {
            if (!long.TryParse(min.Text.Trim(), out var lo) || !long.TryParse(max.Text.Trim(), out var hi))
            {
                output.Text = Loc.Get("ToolDetail_InvalidNumber");
                return;
            }

            if (lo > hi)
            {
                output.Text = Loc.Get("ToolDetail_RandomInvalidRange");
                return;
            }

            if (!int.TryParse(count.Text.Trim(), out var n) || n < 1 || n > 100)
            {
                output.Text = Loc.Get("ToolDetail_InvalidCount");
                return;
            }

            var lines = new List<string>();
            for (var i = 0; i < n; i++)
            {
                lines.Add(System.Security.Cryptography.RandomNumberGenerator.GetInt32((int)Math.Max(int.MinValue, lo), (int)Math.Min(int.MaxValue, hi) + 1).ToString());
            }

            output.Text = string.Join('\n', lines);
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_Random", (_, _) => Copy(output.Text));

        return MakeCard(MakeRow(min, max, count), MakeRow(generate, copy), output);
    }

    private FrameworkElement BuildSystemInfo()
    {
        var output = MakeBox(Loc.Get("ToolDetail_Output"), "");
        output.IsReadOnly = true;
        output.AcceptsReturn = true;

        var refresh = MakeAction("ToolDetail_Refresh", "SystemInfo_Refresh", (_, _) =>
        {
            output.Text = Loc.Get("ToolDetail_Loading");
            RefreshSystemInfo(output);
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_SystemInfo", (_, _) => Copy(output.Text));

        output.Loaded += (_, _) =>
        {
            if (string.IsNullOrEmpty(output.Text))
            {
                output.Text = Loc.Get("ToolDetail_Loading");
                RefreshSystemInfo(output);
            }
        };

        return MakeCard(MakeRow(refresh, copy), output);
    }

    private static async void RefreshSystemInfo(TextBox output)
    {
        var text = await Task.Run(SystemReport.Build);
        output.DispatcherQueue.TryEnqueue(() => output.Text = text);
    }

    private FrameworkElement BuildTimestamp()
    {
        var now = MakeBox(Loc.Get("ToolDetail_CurrentTimestamp"), "", multiline: false, DateTimeOffset.Now.ToUnixTimeSeconds().ToString());
        now.IsReadOnly = true;

        var ts = MakeBox(Loc.Get("ToolDetail_Timestamp"), Loc.Get("ToolDetail_TimestampPlaceholder"), multiline: false);
        var stamp = MakeBox(Loc.Get("ToolDetail_Time"), Loc.Get("ToolDetail_TimePlaceholder"), multiline: false);

        var toTime = MakeAction("ToolDetail_ToTime", "Timestamp_ToTime", (_, _) =>
        {
            if (long.TryParse(ts.Text.Trim(), out var value))
            {
                stamp.Text = DateTimeOffset.FromUnixTimeSeconds(value).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                stamp.Text = Loc.Get("ToolDetail_InvalidTimestamp");
            }
        });

        var toStamp = MakeAction("ToolDetail_ToTimestamp", "Timestamp_ToStamp", (_, _) =>
        {
            if (DateTimeOffset.TryParse(stamp.Text.Trim(), out var value))
            {
                ts.Text = value.ToUnixTimeSeconds().ToString();
            }
            else
            {
                ts.Text = Loc.Get("ToolDetail_InvalidTime");
            }
        });

        ts.TextChanged += (_, _) =>
        {
            if (long.TryParse(ts.Text.Trim(), out var value))
            {
                stamp.Text = DateTimeOffset.FromUnixTimeSeconds(value).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            }
        };

        return MakeCard(now, ts, stamp, MakeRow(toTime, toStamp));
    }

    private FrameworkElement BuildRegex()
    {
        var pattern = MakeBox(Loc.Get("ToolDetail_RegexPattern"), Loc.Get("ToolDetail_RegexPatternPlaceholder"), multiline: false);
        var sample = MakeBox(Loc.Get("ToolDetail_TestText"), Loc.Get("ToolDetail_TestTextPlaceholder"));

        var highlight = new TextBox
        {
            Header = Loc.Get("ToolDetail_MatchResult"),
            IsReadOnly = true,
            TextWrapping = TextWrapping.Wrap,
            MinHeight = 100
        };

        var run = MakeAction("ToolDetail_Match", "Regex_Match", (_, _) =>
        {
            try
            {
                var regex = new System.Text.RegularExpressions.Regex(pattern.Text);
                var matches = regex.Matches(sample.Text);
                if (matches.Count == 0)
                {
                    highlight.Text = Loc.Get("ToolDetail_NoMatch");
                    return;
                }

                var lines = new List<string>();
                for (var i = 0; i < matches.Count; i++)
                {
                    lines.Add($"[{i + 1}] {matches[i].Value}  ({Loc.Get("ToolDetail_MatchAt")} {matches[i].Index})");
                }

                highlight.Text = string.Format(Loc.Get("ToolDetail_MatchCountFormat"), matches.Count) + "\n" + string.Join('\n', lines);
            }
            catch (Exception ex)
            {
                highlight.Text = Loc.Get("ToolDetail_RegexInvalid") + ex.Message;
            }
        });

        return MakeCard(pattern, sample, MakeRow(run), highlight);
    }

    private FrameworkElement BuildHash()
    {
        var input = MakeBox(Loc.Get("ToolDetail_InputText"), Loc.Get("ToolDetail_HashPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_Output"), Loc.Get("ToolDetail_HashOutputPlaceholder"));
        output.IsReadOnly = true;

        var md5 = MakeActionText("MD5", "Hash_Md5", (_, _) => output.Text = Hash(input.Text, MD5.HashData));
        var sha1 = MakeActionText("SHA1", "Hash_Sha1", (_, _) => output.Text = Hash(input.Text, SHA1.HashData));
        var sha256 = MakeActionText("SHA256", "Hash_Sha256", (_, _) => output.Text = Hash(input.Text, SHA256.HashData));
        var sha512 = MakeActionText("SHA512", "Hash_Sha512", (_, _) => output.Text = Hash(input.Text, SHA512.HashData));
        var copy = MakeAction("ToolDetail_Copy", "Copy_Hash", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(md5, sha1, sha256, sha512, copy), output);
    }

    private static string Hash(string text, Func<byte[], byte[]> compute)
    {
        var bytes = compute(Encoding.UTF8.GetBytes(text));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private FrameworkElement BuildUnitConvert()
    {
        var value = MakeBox(Loc.Get("ToolDetail_Number"), Loc.Get("ToolDetail_NumberPlaceholder"), multiline: false);
        var result = MakeBox(Loc.Get("ToolDetail_ConvertResult"), "");
        result.IsReadOnly = true;

        var convert = MakeAction("ToolDetail_ConvertBytes", "Size_Convert", (_, _) =>
        {
            if (!double.TryParse(value.Text.Trim(), out var bytes))
            {
                result.Text = Loc.Get("ToolDetail_InvalidNumber");
                return;
            }

            var lines = new List<string>
            {
                $"{Loc.Get("ToolDetail_Byte")}：{bytes:N0} B",
                $"{Loc.Get("ToolDetail_KiloByte")}：{bytes / 1024:N2} KB",
                $"{Loc.Get("ToolDetail_MegaByte")}：{bytes / 1024d / 1024:N2} MB",
                $"{Loc.Get("ToolDetail_GigaByte")}：{bytes / 1024d / 1024 / 1024:N2} GB",
                $"{Loc.Get("ToolDetail_TeraByte")}：{bytes / 1024d / 1024 / 1024 / 1024:N2} TB"
            };
            result.Text = string.Join('\n', lines);
        });

        return MakeCard(value, MakeRow(convert), result);
    }

    private FrameworkElement BuildCron()
    {
        var expr = MakeBox(Loc.Get("ToolDetail_CronExpr"), Loc.Get("ToolDetail_CronExprPlaceholder"), multiline: false, "*/5 * * * *");
        var count = MakeBox(Loc.Get("ToolDetail_CronMinutes"), "10", multiline: false, "10");
        var output = MakeBox(Loc.Get("ToolDetail_CronNext"), "");
        output.IsReadOnly = true;

        var run = MakeAction("ToolDetail_CronRun", "Cron_Run", (_, _) =>
        {
            if (!CronExpression.TryParse(expr.Text, out var cron))
            {
                output.Text = Loc.Get("ToolDetail_CronInvalid");
                return;
            }

            var n = int.TryParse(count.Text.Trim(), out var parsed) ? Math.Clamp(parsed, 1, 50) : 10;
            var lines = new List<string>();
            var time = DateTime.Now.AddSeconds(-DateTime.Now.Second).AddMilliseconds(-DateTime.Now.Millisecond);
            for (var i = 0; i < n; i++)
            {
                var next = cron!.Next(time);
                if (next is null)
                {
                    lines.Add(Loc.Get("ToolDetail_CronNone"));
                    break;
                }

                lines.Add(next.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                time = next.Value;
            }

            output.Text = lines.Count == 0 ? Loc.Get("ToolDetail_CronNone") : string.Join('\n', lines);
        });

        return MakeCard(expr, MakeRow(count, run), output);
    }

    private sealed class CronExpression
    {
        private readonly HashSet<int> _minutes;
        private readonly HashSet<int> _hours;
        private readonly HashSet<int> _days;
        private readonly HashSet<int> _months;
        private readonly HashSet<int> _weekdays;
        private readonly bool _dayRestricted;
        private readonly bool _weekdayRestricted;

        private CronExpression(HashSet<int> minutes, HashSet<int> hours, HashSet<int> days, HashSet<int> months, HashSet<int> weekdays, string dayField, string weekdayField)
        {
            _minutes = minutes;
            _hours = hours;
            _days = days;
            _months = months;
            _weekdays = weekdays;
            _dayRestricted = dayField != "*";
            _weekdayRestricted = weekdayField != "*";
        }

        public static bool TryParse(string text, out CronExpression? cron)
        {
            cron = null;
            var fields = (text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length != 5)
            {
                return false;
            }

            if (!TryField(fields[0], 0, 59, out var minutes) ||
                !TryField(fields[1], 0, 23, out var hours) ||
                !TryField(fields[2], 1, 31, out var days) ||
                !TryField(fields[3], 1, 12, out var months) ||
                !TryField(fields[4], 0, 7, out var weekdays))
            {
                return false;
            }

            if (weekdays.Contains(7))
            {
                weekdays.Remove(7);
                weekdays.Add(0);
            }

            cron = new CronExpression(minutes, hours, days, months, weekdays, fields[2], fields[4]);
            return true;
        }

        private static bool TryField(string field, int min, int max, out HashSet<int> values)
        {
            values = new HashSet<int>();
            foreach (var part in field.Split(','))
            {
                var range = part;
                var step = 1;
                var slash = part.IndexOf('/');
                if (slash >= 0)
                {
                    range = part.Substring(0, slash);
                    if (!int.TryParse(part.Substring(slash + 1), out step) || step <= 0)
                    {
                        return false;
                    }
                }

                int from;
                int to;
                if (range == "*")
                {
                    from = min;
                    to = max;
                }
                else if (range.Contains('-'))
                {
                    var halves = range.Split('-');
                    if (halves.Length != 2 || !int.TryParse(halves[0], out from) || !int.TryParse(halves[1], out to))
                    {
                        return false;
                    }
                }
                else
                {
                    if (!int.TryParse(range, out from))
                    {
                        return false;
                    }

                    to = slash >= 0 ? max : from;
                }

                if (from < min || to > max || from > to)
                {
                    return false;
                }

                for (var i = from; i <= to; i += step)
                {
                    values.Add(i);
                }
            }

            return values.Count > 0;
        }

        public DateTime? Next(DateTime from)
        {
            var candidate = from.AddMinutes(1);
            candidate = new DateTime(candidate.Year, candidate.Month, candidate.Day, candidate.Hour, candidate.Minute, 0, candidate.Kind);
            for (var i = 0; i < 527040; i++)
            {
                if (_months.Contains(candidate.Month) && MatchesDay(candidate))
                {
                    if (_hours.Contains(candidate.Hour) && _minutes.Contains(candidate.Minute))
                    {
                        return candidate;
                    }
                }

                candidate = candidate.AddMinutes(1);
            }

            return null;
        }

        private bool MatchesDay(DateTime date)
        {
            var dayOk = _days.Contains(date.Day);
            var weekdayOk = _weekdays.Contains((int)date.DayOfWeek);
            if (_dayRestricted && _weekdayRestricted)
            {
                return dayOk || weekdayOk;
            }

            return dayOk && weekdayOk;
        }
    }

    private FrameworkElement BuildSqlFormat()
    {
        var input = MakeBox(Loc.Get("ToolDetail_SqlInput"), Loc.Get("ToolDetail_SqlPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_SqlOutput"), "");
        output.IsReadOnly = true;

        var keywords = new[]
        {
            "SELECT", "FROM", "WHERE", "GROUP BY", "ORDER BY", "HAVING", "LIMIT", "OFFSET",
            "INNER JOIN", "LEFT JOIN", "RIGHT JOIN", "FULL JOIN", "CROSS JOIN", "JOIN",
            "ON", "AS", "AND", "OR", "UNION ALL", "UNION", "INSERT INTO", "INSERT", "VALUES",
            "UPDATE", "SET", "DELETE FROM", "DELETE", "INTO", "DISTINCT", "CASE", "WHEN",
            "THEN", "ELSE", "END", "IS NULL", "IS NOT NULL", "NOT", "IN", "EXISTS", "LIKE",
            "BETWEEN", "CREATE TABLE", "ALTER TABLE", "DROP TABLE", "PRIMARY KEY", "FOREIGN KEY"
        };

        var format = MakeAction("ToolDetail_SqlFormat", "Sql_Format", (_, _) => output.Text = FormatSql(input.Text, keywords));
        var compress = MakeAction("ToolDetail_SqlCompress", "Sql_Compress", (_, _) =>
        {
            var text = System.Text.RegularExpressions.Regex.Replace(input.Text, @"\s+", " ").Trim();
            if (text.Length > 0)
            {
                text = text.TrimEnd(';') + ";";
            }

            output.Text = text;
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_SqlFormat", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(format, compress, copy), output);
    }

    private static string FormatSql(string source, string[] keywords)
    {
        var text = source ?? string.Empty;
        foreach (var keyword in keywords)
        {
            text = System.Text.RegularExpressions.Regex.Replace(
                text,
                @"\b" + System.Text.RegularExpressions.Regex.Escape(keyword) + @"\b",
                "\u0001" + keyword + "\u0002",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();
        var breakBefore = new[] { "SELECT", "FROM", "WHERE", "GROUP BY", "ORDER BY", "HAVING", "UNION", "UNION ALL", "LIMIT", "INNER JOIN", "LEFT JOIN", "RIGHT JOIN", "FULL JOIN", "CROSS JOIN", "JOIN", "VALUES", "SET" };
        foreach (var keyword in breakBefore)
        {
            text = text.Replace("\u0001" + keyword + "\u0002", "\n" + keyword);
        }

        for (var indent = 1; indent <= 4; indent++)
        {
            var spaces = new string(' ', indent * 4);
            text = text.Replace(",\u0001", "," + Environment.NewLine + spaces + "\u0001");
            text = text.Replace(" AND ", Environment.NewLine + spaces + "AND ");
            text = text.Replace(" OR ", Environment.NewLine + spaces + "OR ");
        }

        text = text.Replace("\u0001", string.Empty).Replace("\u0002", string.Empty);
        return System.Text.RegularExpressions.Regex.Replace(text, @"\n\s*\n", "\n").Trim();
    }

    private FrameworkElement BuildEscape()
    {
        var input = MakeBox(Loc.Get("ToolDetail_EscapeInput"), Loc.Get("ToolDetail_EscapePlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_EscapeOutput"), "");
        output.IsReadOnly = true;

        var escape = MakeAction("ToolDetail_Escape", "Escape_Escape", (_, _) => output.Text = EscapeCode(input.Text));
        var unescape = MakeAction("ToolDetail_Unescape", "Escape_Unescape", (_, _) =>
        {
            try
            {
                output.Text = UnescapeCode(input.Text);
            }
            catch (Exception)
            {
                output.Text = Loc.Get("ToolDetail_EscapeFailed");
            }
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_Escape", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(escape, unescape, copy), output);
    }

    private static string EscapeCode(string text)
    {
        var builder = new StringBuilder();
        foreach (var c in text ?? string.Empty)
        {
            switch (c)
            {
                case '\\': builder.Append("\\\\"); break;
                case '"': builder.Append("\\\""); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default: builder.Append(c); break;
            }
        }

        return builder.ToString();
    }

    private static string UnescapeCode(string text)
    {
        var builder = new StringBuilder();
        var source = text ?? string.Empty;
        for (var i = 0; i < source.Length; i++)
        {
            var c = source[i];
            if (c != '\\' || i + 1 >= source.Length)
            {
                builder.Append(c);
                continue;
            }

            var next = source[++i];
            switch (next)
            {
                case '\\': builder.Append('\\'); break;
                case '"': builder.Append('"'); break;
                case 'n': builder.Append('\n'); break;
                case 'r': builder.Append('\r'); break;
                case 't': builder.Append('\t'); break;
                case 'u':
                    if (i + 4 < source.Length && int.TryParse(source.Substring(i + 1, 4), System.Globalization.NumberStyles.HexNumber, null, out var code))
                    {
                        builder.Append((char)code);
                        i += 4;
                    }
                    else
                    {
                        builder.Append("\\u");
                    }

                    break;
                default:
                    builder.Append('\\').Append(next);
                    break;
            }
        }

        return builder.ToString();
    }

    private FrameworkElement BuildPasswordStrength()
    {
        var input = MakeBox(Loc.Get("ToolDetail_StrengthInput"), Loc.Get("ToolDetail_StrengthPlaceholder"), multiline: false);
        var output = MakeBox(Loc.Get("ToolDetail_StrengthOutput"), "");
        output.IsReadOnly = true;

        input.TextChanged += (_, _) => output.Text = EvaluatePassword(input.Text);

        return MakeCard(input, output);
    }

    private static string EvaluatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return Loc.Get("ToolDetail_StrengthEmpty");
        }

        var score = 0;
        if (password.Length >= 8) score += 20;
        if (password.Length >= 12) score += 15;
        if (password.Length >= 16) score += 15;
        if (password.Any(char.IsLower)) score += 10;
        if (password.Any(char.IsUpper)) score += 10;
        if (password.Any(char.IsDigit)) score += 10;
        if (password.Any(c => !char.IsLetterOrDigit(c))) score += 15;
        if (password.Length >= 8 && password.Select(c => char.ToLowerInvariant(c)).Distinct().Count() >= password.Length / 2) score += 10;

        var levels = Loc.Get("ToolDetail_StrengthLevels").Split('/');
        var level = score switch
        {
            >= 90 => levels[4],
            >= 70 => levels[3],
            >= 50 => levels[2],
            >= 30 => levels[1],
            _ => levels[0]
        };

        var suggestions = new List<string>();
        if (password.Length < 8) suggestions.Add("- " + Loc.Get("ToolDetail_StrengthNeedLength"));
        if (!password.Any(char.IsUpper)) suggestions.Add("- " + Loc.Get("ToolDetail_StrengthNeedUpper"));
        if (!password.Any(char.IsLower)) suggestions.Add("- " + Loc.Get("ToolDetail_StrengthNeedLower"));
        if (!password.Any(char.IsDigit)) suggestions.Add("- " + Loc.Get("ToolDetail_StrengthNeedDigit"));
        if (!password.Any(c => !char.IsLetterOrDigit(c))) suggestions.Add("- " + Loc.Get("ToolDetail_StrengthNeedSymbol"));

        var result = $"{Loc.Get("ToolDetail_StrengthScore")}: {Math.Min(score, 100)}/100\n{Loc.Get("ToolDetail_StrengthLevel")}: {level}";
        if (suggestions.Count > 0)
        {
            result += $"\n{Loc.Get("ToolDetail_StrengthSuggest")}:\n" + string.Join('\n', suggestions);
        }

        return result;
    }

    private FrameworkElement BuildLineNumber()
    {
        var input = MakeBox(Loc.Get("ToolDetail_LineInput"), Loc.Get("ToolDetail_LinePlaceholder"));
        var start = MakeBox(Loc.Get("ToolDetail_LineStart"), "1", multiline: false, "1");
        var separator = MakeBox(Loc.Get("ToolDetail_LineSeparator"), ". ", multiline: false, ". ");
        var output = MakeBox(Loc.Get("ToolDetail_LineOutput"), "");
        output.IsReadOnly = true;

        var add = MakeAction("ToolDetail_LineAdd", "Line_Add", (_, _) =>
        {
            var from = int.TryParse(start.Text.Trim(), out var parsed) ? parsed : 1;
            var sep = string.IsNullOrEmpty(separator.Text) ? " " : separator.Text;
            var lines = input.Text.Replace("\r\n", "\n").Split('\n');
            output.Text = string.Join('\n', lines.Select((line, index) => $"{from + index}{sep}{line}"));
        });

        var remove = MakeAction("ToolDetail_LineRemove", "Line_Remove", (_, _) =>
        {
            var lines = input.Text.Replace("\r\n", "\n").Split('\n');
            var sep = separator.Text;
            output.Text = string.Join('\n', lines.Select(line =>
            {
                var text = line.TrimStart();
                var digits = 0;
                while (digits < text.Length && char.IsDigit(text[digits])) digits++;
                if (digits == 0) return line;
                var rest = text.Substring(digits);
                if (!string.IsNullOrEmpty(sep) && rest.StartsWith(sep, StringComparison.Ordinal))
                {
                    rest = rest.Substring(sep.Length);
                }
                else
                {
                    rest = rest.TrimStart('.', '、', ')', ':', ' ');
                }

                return rest;
            }));
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_LineNumber", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(start, separator), MakeRow(add, remove, copy), output);
    }

    private FrameworkElement BuildDateCalc()
    {
        var from = MakeBox(Loc.Get("ToolDetail_DateFrom"), "yyyy-MM-dd", multiline: false, DateTime.Today.ToString("yyyy-MM-dd"));
        var to = MakeBox(Loc.Get("ToolDetail_DateTo"), "yyyy-MM-dd", multiline: false, DateTime.Today.ToString("yyyy-MM-dd"));
        var offset = MakeBox(Loc.Get("ToolDetail_DateOffset"), "30", multiline: false, "30");
        var output = MakeBox(Loc.Get("ToolDetail_DateResult"), "");
        output.IsReadOnly = true;

        var between = MakeAction("ToolDetail_DateCalcBetween", "DateCalc_Between", (_, _) =>
        {
            if (!DateTime.TryParse(from.Text.Trim(), out var start) || !DateTime.TryParse(to.Text.Trim(), out var end))
            {
                output.Text = Loc.Get("ToolDetail_DateInvalid");
                return;
            }

            var days = (int)(end.Date - start.Date).TotalDays;
            output.Text = $"{Loc.Get("ToolDetail_DateDays")}: {Math.Abs(days)}";
        });

        var add = MakeAction("ToolDetail_DateCalcOffset", "DateCalc_Offset", (_, _) =>
        {
            if (!DateTime.TryParse(from.Text.Trim(), out var start) || !int.TryParse(offset.Text.Trim(), out var days))
            {
                output.Text = Loc.Get("ToolDetail_DateInvalid");
                return;
            }

            var result = start.Date.AddDays(days);
            output.Text = $"{Loc.Get("ToolDetail_DateResult")}: {result:yyyy-MM-dd} ({result:dddd})";
        });

        return MakeCard(from, to, MakeRow(between), offset, MakeRow(add), output);
    }

    private FrameworkElement BuildSortText()
    {
        var input = MakeBox(Loc.Get("ToolDetail_SortInput"), Loc.Get("ToolDetail_SortPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_SortOutput"), "");
        output.IsReadOnly = true;

        var lines = () => input.Text.Replace("\r\n", "\n").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0);

        var asc = MakeAction("ToolDetail_SortAsc", "Sort_Asc", (_, _) => output.Text = string.Join('\n', lines().OrderBy(l => l, StringComparer.CurrentCulture)));
        var desc = MakeAction("ToolDetail_SortDesc", "Sort_Desc", (_, _) => output.Text = string.Join('\n', lines().OrderByDescending(l => l, StringComparer.CurrentCulture)));
        var byLength = MakeAction("ToolDetail_SortLength", "Sort_Length", (_, _) => output.Text = string.Join('\n', lines().OrderBy(l => l.Length)));
        var reverse = MakeAction("ToolDetail_SortReverse", "Sort_Reverse", (_, _) => output.Text = string.Join('\n', lines().Reverse()));
        var copy = MakeAction("ToolDetail_Copy", "Copy_SortText", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(asc, desc, byLength, reverse, copy), output);
    }

    private FrameworkElement BuildDedupe()
    {
        var input = MakeBox(Loc.Get("ToolDetail_DedupInput"), Loc.Get("ToolDetail_DedupPlaceholder"));
        var output = MakeBox(Loc.Get("ToolDetail_DedupOutput"), "");
        output.IsReadOnly = true;

        var run = MakeAction("ToolDetail_DedupRun", "Dedup_Run", (_, _) =>
        {
            var lines = input.Text.Replace("\r\n", "\n").Split('\n').Where(l => l.Trim().Length > 0).ToList();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var unique = new List<string>();
            foreach (var line in lines)
            {
                var key = line.Trim();
                if (seen.Add(key))
                {
                    unique.Add(line);
                }
            }

            output.Text = string.Join('\n', unique) + "\n\n" + string.Format(Loc.Get("ToolDetail_DedupStats"), lines.Count, unique.Count, lines.Count - unique.Count);
        });
        var copy = MakeAction("ToolDetail_Copy", "Copy_Dedupe", (_, _) => Copy(output.Text));

        return MakeCard(input, MakeRow(run, copy), output);
    }

    private FrameworkElement BuildImageSize()
    {
        var width = MakeBox(Loc.Get("ToolDetail_SizeWidth"), "1920", multiline: false, "1920");
        var height = MakeBox(Loc.Get("ToolDetail_SizeHeight"), "1080", multiline: false, "1080");
        var ratio = MakeBox(Loc.Get("ToolDetail_SizeRatio"), "50", multiline: false, "50");
        var output = MakeBox(Loc.Get("ToolDetail_SizeOutput"), "");
        output.IsReadOnly = true;

        var calc = MakeAction("ToolDetail_SizeCalc", "SizeCalc_Run", (_, _) =>
        {
            if (!double.TryParse(width.Text.Trim(), out var w) || !double.TryParse(height.Text.Trim(), out var h) || !double.TryParse(ratio.Text.Trim(), out var r) || w <= 0 || h <= 0)
            {
                output.Text = Loc.Get("ToolDetail_InvalidNumber");
                return;
            }

            var scale = r <= 0 ? 1 : r / 100;
            var newW = (int)Math.Round(w * scale);
            var newH = (int)Math.Round(h * scale);
            output.Text = string.Join('\n', new[]
            {
                $"{Loc.Get("ToolDetail_SizeResult")}: {newW} × {newH} px",
                $"{Loc.Get("ToolDetail_SizeAspect")}: {newW / (double)newH:F4}",
                $"{Loc.Get("ToolDetail_SizePixels")}: {(long)newW * newH:N0}"
            });
        });

        return MakeCard(MakeRow(width, height), MakeRow(ratio, calc), output);
    }

    private FrameworkElement BuildSpeed()
    {
        var value = MakeBox(Loc.Get("ToolDetail_SpeedValue"), "1", multiline: false, "1");
        var unit = new ComboBox { Header = Loc.Get("ToolDetail_SpeedUnit"), MinWidth = 140 };
        unit.Items.Add(new ComboBoxItem { Content = "km/h" });
        unit.Items.Add(new ComboBoxItem { Content = "m/s" });
        unit.Items.Add(new ComboBoxItem { Content = "mph" });
        unit.Items.Add(new ComboBoxItem { Content = "kt" });
        unit.SelectedIndex = 0;
        var output = MakeBox(Loc.Get("ToolDetail_SpeedOutput"), "");
        output.IsReadOnly = true;

        var calc = MakeAction("ToolDetail_SpeedCalc", "SpeedCalc_Run", (_, _) =>
        {
            if (!double.TryParse(value.Text.Trim(), out var v))
            {
                output.Text = Loc.Get("ToolDetail_InvalidNumber");
                return;
            }

            var metersPerSecond = unit.SelectedIndex switch
            {
                1 => v,
                2 => v * 0.44704,
                3 => v * 0.514444,
                _ => v / 3.6
            };

            output.Text = string.Join('\n', new[]
            {
                $"km/h: {metersPerSecond * 3.6:F3}",
                $"m/s: {metersPerSecond:F3}",
                $"mph: {metersPerSecond / 0.44704:F3}",
                $"kt: {metersPerSecond / 0.514444:F3}"
            });
        });

        return MakeCard(MakeRow(value, unit), MakeRow(calc), output);
    }

    private FrameworkElement BuildDuration()
    {
        var value = MakeBox(Loc.Get("ToolDetail_TimeValue"), "60", multiline: false, "60");
        var unit = new ComboBox { Header = Loc.Get("ToolDetail_TimeUnit"), MinWidth = 140 };
        var unitNames = new[] { Loc.Get("ToolDetail_UnitSecond"), Loc.Get("ToolDetail_UnitMinute"), Loc.Get("ToolDetail_UnitHour"), Loc.Get("ToolDetail_UnitDay") };
        foreach (var name in unitNames)
        {
            unit.Items.Add(new ComboBoxItem { Content = name });
        }
        unit.SelectedIndex = 0;
        var output = MakeBox(Loc.Get("ToolDetail_TimeOutput"), "");
        output.IsReadOnly = true;

        var calc = MakeAction("ToolDetail_TimeCalc", "TimeCalc_Run", (_, _) =>
        {
            if (!double.TryParse(value.Text.Trim(), out var v))
            {
                output.Text = Loc.Get("ToolDetail_InvalidNumber");
                return;
            }

            var seconds = unit.SelectedIndex switch
            {
                1 => v * 60,
                2 => v * 3600,
                3 => v * 86400,
                _ => v
            };
            var span = TimeSpan.FromSeconds(seconds);
            output.Text = string.Join('\n', new[]
            {
                $"{Loc.Get("ToolDetail_UnitSecond")}: {seconds:N3}",
                $"{Loc.Get("ToolDetail_UnitMinute")}: {seconds / 60:N3}",
                $"{Loc.Get("ToolDetail_UnitHour")}: {seconds / 3600:N3}",
                $"{Loc.Get("ToolDetail_UnitDay")}: {seconds / 86400:N3}",
                $"{Loc.Get("ToolDetail_TimeFormat")}: {(int)span.TotalDays}d {span.Hours}h {span.Minutes}m {span.Seconds}s"
            });
        });

        return MakeCard(MakeRow(value, unit), MakeRow(calc), output);
    }

    private FrameworkElement BuildBmi()
    {
        var height = MakeBox(Loc.Get("ToolDetail_BmiHeight"), "175", multiline: false, "175");
        var weight = MakeBox(Loc.Get("ToolDetail_BmiWeight"), "70", multiline: false, "70");
        var output = MakeBox(Loc.Get("ToolDetail_BmiOutput"), "");
        output.IsReadOnly = true;

        var calc = MakeAction("ToolDetail_BmiCalc", "BmiCalc_Run", (_, _) =>
        {
            if (!double.TryParse(height.Text.Trim(), out var h) || !double.TryParse(weight.Text.Trim(), out var w) || h <= 0 || w <= 0)
            {
                output.Text = Loc.Get("ToolDetail_BmiInvalid");
                return;
            }

            var meters = h / 100;
            var bmi = w / (meters * meters);
            var level = bmi switch
            {
                < 18.5 => Loc.Get("ToolDetail_BmiVeryThin"),
                < 24 => Loc.Get("ToolDetail_BmiNormal"),
                < 28 => Loc.Get("ToolDetail_BmiOver"),
                _ => Loc.Get("ToolDetail_BmiObese")
            };
            var ideal = 18.5 * meters * meters;
            var maxIdeal = 23.9 * meters * meters;
            output.Text = string.Join('\n', new[]
            {
                $"{Loc.Get("ToolDetail_BmiValue")}: {bmi:F1}",
                $"{Loc.Get("ToolDetail_BmiLevel")}: {level}",
                $"{Loc.Get("ToolDetail_BmiIdeal")}: {ideal:F1} ~ {maxIdeal:F1} kg"
            });
        });

        return MakeCard(MakeRow(height, weight), MakeRow(calc), output);
    }

    private FrameworkElement BuildRoman()
    {
        var input = MakeBox(Loc.Get("ToolDetail_RomanInput"), Loc.Get("ToolDetail_RomanPlaceholder"), multiline: false);
        var output = MakeBox(Loc.Get("ToolDetail_RomanOutput"), "");
        output.IsReadOnly = true;

        var toRoman = MakeAction("ToolDetail_RomanToRoman", "Roman_ToRoman", (_, _) =>
        {
            if (!int.TryParse(input.Text.Trim(), out var number) || number < 1 || number > 3999)
            {
                output.Text = Loc.Get("ToolDetail_RomanInvalid");
                return;
            }

            output.Text = ToRoman(number);
        });

        var toNumber = MakeAction("ToolDetail_RomanToNumber", "Roman_ToNumber", (_, _) =>
        {
            var value = FromRoman(input.Text.Trim().ToUpperInvariant());
            output.Text = value > 0 ? value.ToString() : Loc.Get("ToolDetail_RomanInvalid");
        });

        return MakeCard(input, MakeRow(toRoman, toNumber), output);
    }

    private static string ToRoman(int number)
    {
        var map = new (int Value, string Symbol)[]
        {
            (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"),
            (90, "XC"), (50, "L"), (40, "XL"), (10, "X"), (9, "IX"),
            (5, "V"), (4, "IV"), (1, "I")
        };
        var builder = new StringBuilder();
        foreach (var (value, symbol) in map)
        {
            while (number >= value)
            {
                builder.Append(symbol);
                number -= value;
            }
        }

        return builder.ToString();
    }

    private static int FromRoman(string text)
    {
        if (text.Length == 0) return 0;
        var map = new Dictionary<char, int>
        {
            ['I'] = 1,
            ['V'] = 5,
            ['X'] = 10,
            ['L'] = 50,
            ['C'] = 100,
            ['D'] = 500,
            ['M'] = 1000
        };
        for (var i = 0; i < text.Length; i++)
        {
            if (!map.ContainsKey(text[i])) return 0;
        }

        var total = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var current = map[text[i]];
            var next = i + 1 < text.Length ? map[text[i + 1]] : 0;
            total += current < next ? -current : current;
        }

        return total is > 0 and < 4000 && ToRoman(total) == text ? total : 0;
    }

    private FrameworkElement BuildNumberBase()
    {
        var value = MakeBox(Loc.Get("ToolDetail_BaseValue"), "255", multiline: false, "255");
        var source = new ComboBox { Header = Loc.Get("ToolDetail_BaseFrom"), MinWidth = 110 };
        foreach (var name in new[] { "2", "8", "10", "16" })
        {
            source.Items.Add(new ComboBoxItem { Content = name });
        }
        source.SelectedIndex = 2;
        var output = MakeBox(Loc.Get("ToolDetail_BaseOutput"), "");
        output.IsReadOnly = true;

        var calc = MakeAction("ToolDetail_BaseCalc", "BaseCalc_Run", (_, _) =>
        {
            var text = (value.Text ?? string.Empty).Trim().Replace("_", "");
            var bases = new[] { 2, 8, 10, 16 };
            var baseIndex = Math.Clamp(source.SelectedIndex, 0, 3);
            try
            {
                var number = Convert.ToInt64(text, bases[baseIndex]);
                output.Text = string.Join('\n', new[]
                {
                    $"BIN: {Convert.ToString(number, 2)}",
                    $"OCT: {Convert.ToString(number, 8)}",
                    $"DEC: {number}",
                    $"HEX: {Convert.ToString(number, 16).ToUpperInvariant()}",
                    $"char: {(number >= 32 && number < 0x10FFFF ? ((char)number).ToString() : "-")}"
                });
            }
            catch (Exception)
            {
                output.Text = Loc.Get("ToolDetail_BaseInvalid");
            }
        });

        return MakeCard(MakeRow(value, source), MakeRow(calc), output);
    }

    private FrameworkElement BuildEnvPath()
    {
        var output = MakeBox(Loc.Get("ToolDetail_EnvOutput"), "");
        output.IsReadOnly = true;

        void Refresh()
        {
            var builder = new StringBuilder();
            builder.AppendLine($"Windows: {Environment.GetFolderPath(Environment.SpecialFolder.Windows)}");
            builder.AppendLine($"System: {Environment.SystemDirectory}");
            builder.AppendLine($"System32: {Environment.GetFolderPath(Environment.SpecialFolder.System)}");
            builder.AppendLine($"Program Files: {Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)}");
            builder.AppendLine($"Temp: {Environment.GetEnvironmentVariable("TEMP")}");
            builder.AppendLine($"AppData: {Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}");
            builder.AppendLine($"LocalAppData: {Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}");
            builder.AppendLine($"Desktop: {Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}");
            builder.AppendLine($"Documents: {Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)}");
            builder.AppendLine($"Downloads: {Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")}");
            output.Text = builder.ToString();
        }

        Refresh();

        var copy = MakeAction("ToolDetail_Copy", "Copy_EnvPath", (_, _) => Copy(output.Text));

        return MakeCard(MakeRow(copy), output);
    }


    private FrameworkElement BuildMouse()
    {
        var pos = new TextBlock
        {
            FontSize = 13,
            Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        };

        var xBox = new NumberBox
        {
            Header = Loc.Get("Mouse_X"),
            Minimum = 0,
            Maximum = 100000,
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
            Value = double.NaN
        };
        var yBox = new NumberBox
        {
            Header = Loc.Get("Mouse_Y"),
            Minimum = 0,
            Maximum = 100000,
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
            Value = double.NaN
        };
        xBox.Width = 160;
        yBox.Width = 160;

        var status = new TextBlock
        {
            FontSize = 12,
            Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
            TextWrapping = TextWrapping.Wrap
        };

        void Refresh()
        {
            var (cx, cy) = MouseControl.GetPosition();
            pos.Text = string.Format(Loc.Get("Mouse_Current"), cx, cy);
            if (double.IsNaN(xBox.Value))
            {
                xBox.Value = cx;
            }

            if (double.IsNaN(yBox.Value))
            {
                yBox.Value = cy;
            }
        }

        Refresh();

        void DoRead()
        {
            var (cx, cy) = MouseControl.GetPosition();
            xBox.Value = cx;
            yBox.Value = cy;
            pos.Text = string.Format(Loc.Get("Mouse_Current"), cx, cy);
            status.Text = string.Format(Loc.Get("Mouse_Current"), cx, cy);
        }

        void DoMove()
        {
            var ok = MouseControl.MoveTo((int)xBox.Value, (int)yBox.Value);
            status.Text = ok
                ? string.Format(Loc.Get("Mouse_MovedTo"), (int)xBox.Value, (int)yBox.Value)
                : Loc.Get("Mouse_MoveFailed");
            Refresh();
        }

        void DoLeft()
        {
            MouseControl.Click(0);
            status.Text = Loc.Get("Mouse_Clicked");
        }

        void DoRight()
        {
            MouseControl.Click(1);
            status.Text = Loc.Get("Mouse_Clicked");
        }

        void DoMiddle()
        {
            MouseControl.Click(2);
            status.Text = Loc.Get("Mouse_Clicked");
        }

        void DoDouble()
        {
            MouseControl.Click(0);
            System.Threading.Thread.Sleep(80);
            MouseControl.Click(0);
            status.Text = Loc.Get("Mouse_Clicked");
        }

        void DoScrollUp()
        {
            MouseControl.Scroll(120);
            status.Text = Loc.Get("Mouse_Scrolled");
        }

        void DoScrollDown()
        {
            MouseControl.Scroll(-120);
            status.Text = Loc.Get("Mouse_Scrolled");
        }

        var actions = new (string Id, Func<string> Label, Action Run)[]
        {
            ("Mouse_Read", () => Loc.Get("Mouse_Read"), DoRead),
            ("Mouse_Move", () => Loc.Get("Mouse_Move"), DoMove),
            ("Mouse_Left", () => Loc.Get("Mouse_Left"), DoLeft),
            ("Mouse_Right", () => Loc.Get("Mouse_Right"), DoRight),
            ("Mouse_Middle", () => Loc.Get("Mouse_Middle"), DoMiddle),
            ("Mouse_Double", () => Loc.Get("Mouse_Double"), DoDouble),
            ("Mouse_ScrollUp", () => Loc.Get("Mouse_ScrollUp"), DoScrollUp),
            ("Mouse_ScrollDown", () => Loc.Get("Mouse_ScrollDown"), DoScrollDown)
        };

        var buttons = new List<(string Id, Button Button)>();
        foreach (var item in actions)
        {
            var btn = MakeButton(item.Label(), (_, _) => item.Run());
            HotkeyBindings[item.Id] = item.Run;
            buttons.Add((item.Id, btn));
        }

        var legacyToggle = new ToggleSwitch
        {
            Header = Loc.Get("Mouse_Legacy"),
            OnContent = Loc.Get("Mouse_LegacyOn"),
            OffContent = Loc.Get("Mouse_LegacyOff"),
            IsOn = MouseControl.UseLegacyApi
        };

        var legacyNote = new TextBlock
        {
            FontSize = 12,
            Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
            TextWrapping = TextWrapping.Wrap,
            Text = Loc.Get("Mouse_LegacyDesc")
        };

        legacyToggle.Toggled += (_, _) =>
        {
            MouseControl.UseLegacyApi = legacyToggle.IsOn;
            AppSettings.UseLegacyMouseApi = legacyToggle.IsOn;
            AppSettings.Save();
            status.Text = legacyToggle.IsOn ? Loc.Get("Mouse_ApiLegacy") : Loc.Get("Mouse_ApiModern");
        };

        var leftColumn = new StackPanel { Spacing = 10 };
        leftColumn.Children.Add(pos);
        leftColumn.Children.Add(MakeRow(xBox, yBox, buttons[0].Button, buttons[1].Button));
        leftColumn.Children.Add(MakeRow(buttons[2].Button, buttons[3].Button, buttons[4].Button, buttons[5].Button));
        leftColumn.Children.Add(MakeRow(buttons[6].Button, buttons[7].Button));
        leftColumn.Children.Add(status);
        leftColumn.Children.Add(legacyToggle);
        leftColumn.Children.Add(legacyNote);

        var rightColumn = new StackPanel { Spacing = 8 };
        rightColumn.Children.Add(new TextBlock
        {
            Text = Loc.Get("Mouse_HotkeyTitle"),
            FontSize = 14,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
        });
        rightColumn.Children.Add(new TextBlock
        {
            Text = Loc.Get("Mouse_HotkeyDesc"),
            FontSize = 12,
            Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
            TextWrapping = TextWrapping.Wrap
        });

        foreach (var item in actions)
        {
            rightColumn.Children.Add(HotkeyRow(item.Id, item.Label(), item.Run));
        }

        var grid = new Grid { ColumnSpacing = 16 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(260) });
        Grid.SetColumn(rightColumn, 1);
        grid.Children.Add(leftColumn);
        grid.Children.Add(rightColumn);

        return MakeCard(grid);
    }

    private static string HotkeyText(uint modifiers, uint key)
    {
        var parts = new List<string>();
        if ((modifiers & HotkeyManager.MOD_CONTROL) != 0) { parts.Add("Ctrl"); }
        if ((modifiers & HotkeyManager.MOD_ALT) != 0) { parts.Add("Alt"); }
        if ((modifiers & HotkeyManager.MOD_SHIFT) != 0) { parts.Add("Shift"); }
        if ((modifiers & HotkeyManager.MOD_WIN) != 0) { parts.Add("Win"); }
        parts.Add(KeyLabel(key));
        return string.Join(" + ", parts);
    }

    private static IEnumerable<(string Label, int Vk)> HotkeyKeys()
    {
        for (var vk = 0x30; vk <= 0x39; vk++)
        {
            yield return (((char)vk).ToString(), vk);
        }

        for (var vk = 0x41; vk <= 0x5A; vk++)
        {
            yield return (((char)vk).ToString(), vk);
        }


        var extras = new (string Label, int Vk)[]
        {
            ("Tab", 0x09),
            ("Enter", 0x0D),
            ("Esc", 0x1B),
            ("Space", 0x20),
            ("Backspace", 0x08),
            ("Insert", 0x2D),
            ("Delete", 0x2E),
            ("Home", 0x24),
            ("End", 0x23),
            ("PageUp", 0x21),
            ("PageDown", 0x22),
            ("Left", 0x25),
            ("Up", 0x26),
            ("Right", 0x27),
            ("Down", 0x28),
            ("-", 0xBD),
            ("=", 0xBB),
            ("[", 0xDB),
            ("]", 0xDD),
            (",", 0xBC),
            (".", 0xBE),
            ("/", 0xBF),
            (";", 0xBA),
            ("`", 0xC0)
        };

        foreach (var extra in extras)
        {
            yield return extra;
        }
        for (var vk = 0x70; vk <= 0x7B; vk++)
        {
            yield return ($"F{vk - 0x6F}", vk);
        }
    }

    private static string KeyLabel(uint vk) => vk switch
    {
        0x09 => "Tab",
        0x0D => "Enter",
        0x1B => "Esc",
        0x20 => "Space",
        0x08 => "Backspace",
        0x2D => "Insert",
        0x2E => "Delete",
        0x24 => "Home",
        0x23 => "End",
        0x21 => "PageUp",
        0x22 => "PageDown",
        0x25 => "Left",
        0x26 => "Up",
        0x27 => "Right",
        0x28 => "Down",
        0xBD => "-",
        0xBB => "=",
        0xDB => "[",
        0xDD => "]",
        0xBC => ",",
        0xBE => ".",
        0xBF => "/",
        0xBA => ";",
        0xC0 => "`",
        >= 0x70 and <= 0x7B => $"F{vk - 0x6F}",
        >= 0x30 and <= 0x39 => ((char)vk).ToString(),
        >= 0x41 and <= 0x5A => ((char)vk).ToString(),
        _ => vk.ToString()
    };


    private FrameworkElement BuildHiddenPanels()
    {
        var panels = new StackPanel { Spacing = 8 };

        panels.Children.Add(PanelButton("Panels_GodMode", () => HiddenPanels.Open("shell:::{ED7BA470-8E54-465E-825C-99712043E01C}")));
        panels.Children.Add(PanelButton("Panels_DeviceManager", () => HiddenPanels.Open("devmgmt.msc")));
        panels.Children.Add(PanelButton("Panels_DiskManager", () => HiddenPanels.Open("diskmgmt.msc")));
        panels.Children.Add(PanelButton("Panels_Services", () => HiddenPanels.Open("services.msc")));
        panels.Children.Add(PanelButton("Panels_GroupPolicy", () => HiddenPanels.Open("gpedit.msc")));
        panels.Children.Add(PanelButton("Panels_AdvancedPower", () => HiddenPanels.Open("control.exe", "powercfg.cpl,,3")));
        panels.Children.Add(PanelButton("Panels_Network", () => HiddenPanels.Open("ncpa.cpl")));
        panels.Children.Add(PanelButton("Panels_Startup", () => HiddenPanels.Open("shell:startup")));
        panels.Children.Add(PanelButton("Panels_EnvUser", () => HiddenPanels.Open("rundll32.exe", "sysdm.cpl,EditEnvironmentVariables")));
        panels.Children.Add(PanelButton("Panels_SystemProperties", () => HiddenPanels.Open("control.exe", "sysdm.cpl")));
        panels.Children.Add(PanelButton("Panels_StartupApps", () => HiddenPanels.Open("ms-settings:startupapps")));
        panels.Children.Add(PanelButton("Panels_Fonts", () => HiddenPanels.Open("shell:fonts")));
        panels.Children.Add(PanelButton("Panels_Sound", () => HiddenPanels.Open("mmsys.cpl")));
        panels.Children.Add(PanelButton("Panels_DevicesPrinters", () => HiddenPanels.Open("control.exe", "printers")));
        panels.Children.Add(PanelButton("Panels_StorageSense", () => HiddenPanels.Open("ms-settings:storagesense")));
        panels.Children.Add(PanelButton("Panels_OptionalFeatures", () => HiddenPanels.Open("ms-settings:optionalfeatures")));
        panels.Children.Add(PanelButton("Panels_SystemInfoApp", () => HiddenPanels.Open("msinfo32.exe")));
        panels.Children.Add(PanelButton("Panels_DriverStore", () => HiddenPanels.Open("cmd.exe", "/c pnputil /enum-drivers & pause")));
        panels.Children.Add(PanelButton("Panels_Reliability", () => HiddenPanels.Open("perfmon.exe", "/rel")));
        panels.Children.Add(PanelButton("Panels_EventViewer", () => HiddenPanels.Open("eventvwr.msc")));
        panels.Children.Add(PanelButton("Panels_TaskScheduler", () => HiddenPanels.Open("taskschd.msc")));
        panels.Children.Add(PanelButton("Panels_LocalSecurity", () => HiddenPanels.Open("secpol.msc")));
        panels.Children.Add(PanelButton("Panels_Registry", () => HiddenPanels.Open("regedit.exe")));
        panels.Children.Add(PanelButton("Panels_PerfMon", () => HiddenPanels.Open("perfmon.msc")));
        panels.Children.Add(PanelButton("Panels_ResourceMonitor", () => HiddenPanels.Open("resmon.exe")));
        panels.Children.Add(PanelButton("Panels_ComputerMgmt", () => HiddenPanels.Open("compmgmt.msc")));
        panels.Children.Add(PanelButton("Panels_Firewall", () => HiddenPanels.Open("wf.msc")));
        panels.Children.Add(PanelButton("Panels_LocalUsers", () => HiddenPanels.Open("lusrmgr.msc")));
        panels.Children.Add(PanelButton("Panels_SysRestore", () => HiddenPanels.Open("rstrui.exe")));
        panels.Children.Add(PanelButton("Panels_CleanMgr", () => HiddenPanels.Open("cleanmgr.exe")));
        panels.Children.Add(PanelButton("Panels_SharedFolders", () => HiddenPanels.Open("fsmgmt.msc")));
        panels.Children.Add(PanelButton("Panels_OdbcAdmin", () => HiddenPanels.Open("odbcad32.exe")));

        return MakeCard(panels);
    }

    private FrameworkElement PanelButton(string nameKey, Func<(bool Ok, string? Error)> action)
    {
        var text = new StackPanel { Spacing = 2 };
        text.Children.Add(new TextBlock { Text = Loc.Get(nameKey + "_Name"), FontSize = 14 });
        text.Children.Add(new TextBlock
        {
            Text = Loc.Get(nameKey + "_Desc"),
            FontSize = 12,
            Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var error = new TextBlock
        {
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
            Visibility = Visibility.Collapsed,
            Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
        };
        text.Children.Add(error);

        var button = new Button
        {
            Content = text,
            Padding = new Thickness(16, 10, 16, 10),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left
        };

        void Run()
        {
            var result = action();
            if (!result.Ok && result.Error is not null)
            {
                error.Text = Loc.Get("Tool_HiddenPanels_Failed") + result.Error;
                error.Visibility = Visibility.Visible;
                return;
            }

            error.Visibility = Visibility.Collapsed;
        }

        button.Click += (_, _) => Run();

        return button;
    }

    private FrameworkElement HotkeyRow(string actionId, string label, Action run)
    {
        var name = new TextBlock
        {
            Text = label,
            FontSize = 13,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        var badge = HotkeyBadge(actionId, run, label);

        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(badge, 1);
        row.Children.Add(name);
        row.Children.Add(badge);
        return row;
    }


    private FrameworkElement HotkeyBadge(string actionId, Action run, string? caption = null)
    {
        var label = new TextBlock { FontSize = 12, Text = Loc.Get("Mouse_HotkeyNone") };

        void Refresh()
        {
            var entry = HotkeyStore.Get(actionId);
            label.Text = entry is null
                ? Loc.Get("Hotkey_Add")
                : HotkeyText(entry.Value.Modifiers, entry.Value.Key);
        }

        Refresh();

        var btn = new Button
        {
            Content = label,
            Padding = new Thickness(10, 6, 10, 6),
            VerticalAlignment = VerticalAlignment.Center
        };

        btn.Click += async (_, _) =>
        {
            var ok = await ShowHotkeyDialog(actionId, run, caption);
            if (ok)
            {
                Refresh();
            }
        };

        return btn;
    }

    private async Task<bool> ShowHotkeyDialog(string actionId, Action run, string? caption = null)
    {
        var ctrl = new CheckBox { Content = "Ctrl" };
        var alt = new CheckBox { Content = "Alt" };
        var shiftBox = new CheckBox { Content = "Shift" };
        var win = new CheckBox { Content = "Win" };

        var keyBox = new ComboBox { Header = Loc.Get("Mouse_HotkeyKey"), MinWidth = 120 };
        foreach (var key in HotkeyKeys())
        {
            keyBox.Items.Add(new ComboBoxItem { Content = key.Label, Tag = key.Vk });
        }

        keyBox.SelectedIndex = 0;

        var entry = HotkeyStore.Get(actionId);
        if (entry is not null)
        {
            ctrl.IsChecked = (entry.Value.Modifiers & HotkeyManager.MOD_CONTROL) != 0;
            alt.IsChecked = (entry.Value.Modifiers & HotkeyManager.MOD_ALT) != 0;
            shiftBox.IsChecked = (entry.Value.Modifiers & HotkeyManager.MOD_SHIFT) != 0;
            win.IsChecked = (entry.Value.Modifiers & HotkeyManager.MOD_WIN) != 0;
            foreach (var item in keyBox.Items.OfType<ComboBoxItem>())
            {
                if (item.Tag is int v && (uint)v == entry.Value.Key)
                {
                    keyBox.SelectedItem = item;
                    break;
                }
            }
        }

        var status = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap };

        void Collect(out uint mods, out uint vk)
        {
            mods = 0;
            if (ctrl.IsChecked == true) { mods |= HotkeyManager.MOD_CONTROL; }
            if (alt.IsChecked == true) { mods |= HotkeyManager.MOD_ALT; }
            if (shiftBox.IsChecked == true) { mods |= HotkeyManager.MOD_SHIFT; }
            if (win.IsChecked == true) { mods |= HotkeyManager.MOD_WIN; }
            vk = keyBox.SelectedItem is ComboBoxItem item && item.Tag is int tag ? (uint)tag : 0;
        }

        var save = new Button { Content = Loc.Get("Mouse_HotkeySave") };
        var clear = new Button { Content = Loc.Get("Mouse_HotkeyClear") };

        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        actions.Children.Add(save);
        actions.Children.Add(clear);

        var content = new StackPanel { Spacing = 12 };
        content.Children.Add(new TextBlock { Text = Loc.Get("Hotkey_DialogDesc"), TextWrapping = TextWrapping.Wrap, FontSize = 12 });
        content.Children.Add(MakeRow(ctrl, alt, shiftBox, win));
        content.Children.Add(keyBox);
        content.Children.Add(actions);
        content.Children.Add(status);

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = caption is null ? Loc.Get("Hotkey_Title") : Loc.Get("Hotkey_Title") + " · " + caption,
            Content = content,
            CloseButtonText = Loc.Get("Hotkey_Close"),
            DefaultButton = ContentDialogButton.Close
        };

        save.Click += (_, _) =>
        {
            Collect(out var mods, out var vk);
            if (vk == 0 || mods == 0)
            {
                status.Text = Loc.Get("Mouse_HotkeyInvalid");
                return;
            }

            foreach (var other in HotkeyStore.All)
            {
                if (other.Key != actionId && other.Value.Modifiers == mods && other.Value.Key == vk)
                {
                    status.Text = Loc.Get("Hotkey_Duplicate");
                    return;
                }
            }

            if (!HotkeyManager.Register(actionId, mods, vk))
            {
                status.Text = Loc.Get("Mouse_HotkeyConflict");
                return;
            }

            HotkeyStore.Set(actionId, mods, vk);
            HotkeyBindings[actionId] = run;
            dialog.Hide();
        };

        clear.Click += (_, _) =>
        {
            HotkeyManager.Unregister(actionId);
            HotkeyStore.Remove(actionId);
            HotkeyBindings[actionId] = run;
            dialog.Hide();
        };

        var result = await dialog.ShowAsync();
        return HotkeyStore.Get(actionId) is not null;
    }
}
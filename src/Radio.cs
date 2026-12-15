using System.Security;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace MatchZyRadio;

public sealed record Entry(string Label, string Command);
public sealed record Group(string Label, Entry[] Items);
public sealed record Layout(string Title, string TitleColor, string KeyColor, string TextColor,
    string FooterColor, int TimeoutSeconds, string Back, string Next, string Close, Group[] Groups)
{
    // Only parameterless MatchZy actions. Never dispatch arbitrary text from a player or JSON.
    private static readonly HashSet<string> Allowed = new(StringComparer.Ordinal)
    {
        "traj","rethrow","last","listnades","clear","bot","crouchbot","nobots","boost","crouchboost",
        "god","noflash","solid","showspawns","hidespawns","savepos","loadpos","timer","ready","unready",
        "tac","tech","unpause","stay","switch","help","settings","prac","exitprac","t","ct","spec","impacts"
    };

    public static Layout Read(string json)
    {
        var doc = JsonSerializer.Deserialize<Layout>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidDataException("Missing menu");
        foreach (var color in new[] { doc.TitleColor, doc.KeyColor, doc.TextColor, doc.FooterColor })
            if (color == null || !Regex.IsMatch(color, @"\A#[0-9A-Fa-f]{6}\z"))
                throw new InvalidDataException("Colors must be #RRGGBB");
        if (doc.TimeoutSeconds is < 5 or > 120 || doc.Groups is not { Length: >= 1 and <= 35 })
            throw new InvalidDataException("Expected 1–35 groups and timeoutSeconds of 5–120");
        static void Check(string? text)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > 42 || text.Any(char.IsControl))
                throw new InvalidDataException("Use 1–42 printable characters per label");
        }
        Check(doc.Title); Check(doc.Back); Check(doc.Next); Check(doc.Close);
        foreach (var group in doc.Groups)
        {
            if (group?.Items is not { Length: >= 1 and <= 35 })
                throw new InvalidDataException("Expected 1–35 items per group");
            Check(group.Label);
            foreach (var entry in group.Items)
            {
                if (entry == null || !Allowed.Contains(entry.Command))
                    throw new InvalidDataException($"Unsupported MatchZy command '{entry?.Command}'");
                Check(entry.Label);
            }
        }
        return doc;
    }
}

// Display only. The player chooses which, if any, lines to paste into the CS2 console.
public static class KeyHelp
{
    public const string Open = "bind \"F6\" \"css_mzmenu\"";
    public static readonly string Numbers = NumberLine(true);
    public static readonly string Defaults = NumberLine(false);

    private static string NumberLine(bool menu) => string.Join("; ", Enumerable.Range(1, 10).Select(slot =>
    {
        int key = slot % 10;
        string prefix = menu ? $"css_{key}; " : "";
        return $"bind \"{key}\" \"{prefix}slot{slot}\"";
    }));
}

public enum Result { Ignore, Refresh, Close, Dispatch }

public sealed class Radio(Layout layout, double opened)
{
    private const int Size = 7;
    private int group = -1, offset;
    private int Count => group < 0 ? layout.Groups.Length : layout.Groups[group].Items.Length;
    private double expires = opened + layout.TimeoutSeconds;
    public bool Expired(double now) => now >= expires;

    public (Result Action, string? Command) Press(int key, double now)
    {
        if (Expired(now) || key == 0) return (Result.Close, null);
        int index = offset + key - 1;
        if (key == 8 && offset > 0) offset -= Size;
        else if (key == 8 && group >= 0) { offset = group / Size * Size; group = -1; }
        else if (key == 9 && offset + Size < Count) offset += Size;
        else if (key is >= 1 and <= Size && index < Count)
        {
            if (group >= 0) return (Result.Dispatch, "css_" + layout.Groups[group].Items[index].Command);
            group = index;
            offset = 0;
        }
        else return (Result.Ignore, null);
        expires = now + layout.TimeoutSeconds;
        return (Result.Refresh, null);
    }

    public string Html()
    {
        static string Esc(string text) => SecurityElement.Escape(text)!;
        var title = group < 0 ? layout.Title : layout.Groups[group].Label;
        var output = new StringBuilder($"<font color='{layout.TitleColor}'><b>{Esc(title)}</b></font>");
        if (Count > Size) output.Append($"  {offset / Size + 1}/{(Count + Size - 1) / Size}");
        for (int i = offset; i < Math.Min(offset + Size, Count); i++)
        {
            var label = group < 0 ? layout.Groups[i].Label : layout.Groups[group].Items[i].Label;
            output.Append($"<br><font color='{layout.KeyColor}'><b>{i - offset + 1}</b></font>  ");
            output.Append($"<font color='{layout.TextColor}'>{Esc(label)}</font>");
        }
        output.Append($"<br><font class='fontSize-s' color='{layout.FooterColor}'>");
        output.Append("Chat !1–!7  •  ");
        if (group >= 0 || offset > 0) output.Append($"8 {Esc(layout.Back)}  •  ");
        if (offset + Size < Count) output.Append($"9 {Esc(layout.Next)}  •  ");
        return output.Append($"0 {Esc(layout.Close)}</font>").ToString();
    }
}

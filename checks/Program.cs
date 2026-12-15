using MatchZyRadio;
using System.Text.Json;

int count = 0;
void Check(bool ok)
{
    if (!ok) throw new Exception($"Failure at check {count + 1}");
    count++;
}

var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "menu.json"));
var config = Layout.Read(json);
Radio Menu() => new(config, 0);
for (int i = 0; i < config.Groups.Length; i++)
{
    var group = config.Groups[i];
    for (int j = 0; j < group.Items.Length; j++)
    {
        var menu = Menu();
        for (int page = 0; page < i / 7; page++) Check(menu.Press(9, 0).Action == Result.Refresh);
        Check(menu.Press(i % 7 + 1, 0).Action == Result.Refresh);
        for (int page = 0; page < j / 7; page++) Check(menu.Press(9, 1).Action == Result.Refresh);
        Check(menu.Press(j % 7 + 1, 2) == (Result.Dispatch, "css_" + group.Items[j].Command));
    }
}
Check(Menu().Press(0, 0).Action == Result.Close);
Check(Menu().Press(8, 0).Action == Result.Ignore);
Check(Menu().Press(1, config.TimeoutSeconds).Action == Result.Close);
var entries = Enumerable.Range(1, 8).Select(i => new Entry("Entry " + i, "help")).ToArray();
var large = config with { Groups = Enumerable.Range(1, 8).Select(i => new Group("Group " + i, entries)).ToArray() };
var pages = new Radio(large, 0);
Check(pages.Press(9, 1).Action == Result.Refresh);
Check(pages.Press(2, 1).Action == Result.Ignore);
Check(pages.Press(1, 2).Action == Result.Refresh);
Check(pages.Html().Contains("Group 8"));
Check(pages.Press(9, 2).Action == Result.Refresh && pages.Html().Contains("Entry 8"));
Check(pages.Press(8, 2).Action == Result.Refresh && pages.Html().Contains("Entry 1"));
Check(pages.Press(8, 2).Action == Result.Refresh && pages.Html().Contains("Group 8"));
Check(pages.Press(8, 2).Action == Result.Refresh && pages.Html().Contains("Group 1"));
Check(new Radio(config with { Title = "<b>&" }, 0).Html().Contains("&lt;b&gt;&amp;"));
foreach (var bad in new[] { "ready;quit", "rcon", " css_ready", "timer 1", "unknown", "" })
{
    var changed = config with { Groups = [new Group("Test", [new Entry("Test",bad)])] };
    try { Layout.Read(JsonSerializer.Serialize(changed, new JsonSerializerOptions(JsonSerializerDefaults.Web))); Check(false); }
    catch (InvalidDataException) { Check(true); }
}
Check(Menu().Html().Contains("Chat !1–!7"));
Check(KeyHelp.Open == "bind \"F6\" \"css_mzmenu\"");
Check(KeyHelp.Numbers.Length < 512);
foreach (var (line, enable) in new[] { (KeyHelp.Numbers, true), (KeyHelp.Defaults, false) })
{
    string[] commands = line.Split("\"; bind \"");
    Check(commands.Length == 10);
    for (int slot = 1; slot <= 10; slot++)
    {
        int key = slot % 10;
        string action = enable ? $"css_{key}; slot{slot}" : $"slot{slot}";
        Check(line.Contains($"bind \"{key}\" \"{action}\""));
    }
}
Console.WriteLine($"Passed {count} checks.");

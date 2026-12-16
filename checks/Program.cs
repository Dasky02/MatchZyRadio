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
string[] expected =
[
    "Spawns: .spawn, .ctspawn, .tspawn, .bestspawn, .worstspawn",
    "Bots: .bot, .nobots, .crouchbot, .boost, .crouchboost",
    "Nades: .loadnade, .savenade, .importnade, .listnades",
    "Nade Throw: .rethrow, .throwindex <index>, .lastindex, .delay <number>",
    "Utility & Toggles: .clear, .fastforward, .last, .back, .solid, .impacts, .traj",
    "Utility & Toggles: .savepos, .loadpos",
    "Sides & Others: .ct, .t, .spec, .fas, .god, .dryrun, .break, .exitprac"
];
Check(config.Groups.Select(g => g.Label + ": " + string.Join(", ", g.Items.Select(e => e.Label))).SequenceEqual(expected));
Check(config.Groups.Sum(g => g.Items.Length) == 35);
for (int i = 0; i < config.Groups.Length; i++)
{
    var group = config.Groups[i];
    for (int j = 0; j < group.Items.Length; j++)
    {
        var menu = Menu();
        Check(menu.Press(i + 1, 0).Action == Result.Refresh);
        for (int page = 0; page < j / 7; page++) Check(menu.Press(9, 1).Action == Result.Refresh);
        var item = group.Items[j];
        Check(item.Label.Split(' ')[0] == "." + item.Command);
        var result = menu.Press(j % 7 + 1, 2, 3, () => new(10, 12));
        if (item.Command is "loadnade" or "savenade" or "importnade")
            Check(result == (Result.Prompt, item.Command));
        else if (item.Command is "spawn" or "ctspawn" or "tspawn" or "delay" or "back" or "throwindex")
        {
            Check(result.Action == Result.Refresh);
            Check(menu.Press(3, 3, 3) == (Result.Dispatch, "css_" + item.Command + (item.Command == "delay" ? " 1" : " 3")));
        }
        else Check(result == (Result.Dispatch, "css_" + item.Command));
    }
}
Check(SpawnCounts.FromEnabled([0,1,0,1], [1,0,0,0]) == new SpawnCounts(2,3));
Check(SpawnCounts.FromEnabled([], [0,1,1]) == new SpawnCounts(0,2));
Check(SpawnCounts.FromEnabled([], []) == default);
foreach (int team in new[] { 2,3 })
foreach (int kind in new[] { 1,2,3 })
{
    var menu = Menu();
    menu.Press(1,0);
    Check(menu.Press(kind,1,team,() => new(9,15)).Action == Result.Refresh);
    bool ct = kind == 2 || (kind == 1 && team == 3);
    int last = ct ? 9 : 15;
    Check(menu.Html().Contains(ct ? "CT spawn 1" : "T spawn 1"));
    for (int n = 7; n < last; n += 7) Check(menu.Press(9,2,team).Action == Result.Refresh);
    Check(menu.Html().Contains($"spawn {last}"));
    Check(menu.ChatLines().Any(line => line.Contains($"spawn {last}")));
    Check(menu.Press(9,3,team).Action == Result.Ignore);
    Check(menu.Press((last-1)%7+2,3,team).Action == Result.Ignore);
    Check(menu.Press((last-1)%7+1,4,team) == (Result.Dispatch, $"css_{config.Groups[0].Items[kind-1].Command} {last}"));
}
var nested = Menu();
nested.Press(1,0);
Check(nested.Press(1,1,1,()=>new(9,10)).Action == Result.NoSpawns);
Check(nested.Press(2,1,3,()=>new(0,10)).Action == Result.NoSpawns);
nested.Press(1,2,2,()=>new(9,10));
Check(nested.Press(1,3,3).Action == Result.NoSpawns);
nested.Press(9,3);
Check(nested.Press(8,4).Action == Result.Refresh && nested.Html().Contains("T spawn 1"));
Check(nested.Press(8,5).Action == Result.Refresh && nested.Html().Contains(".ctspawn"));
Check(nested.Press(8,6).Action == Result.Refresh && nested.Html().Contains("Bots"));
var values = Menu();
values.Press(4,0);
Check(values.Html().Contains("&lt;index&gt;"));
values.Press(4,1);
values.Press(9,2);
Check(values.Press(1,3) == (Result.Prompt, "delay"));
Check(Arguments.Build("delay","0,25") == "css_delay 0.25");
Check(Arguments.Build("throwindex","2 5 10") == "css_throwindex 2 5 10");
Check(Arguments.Build("back","16") == "css_back 16");
Check(Arguments.Build("loadnade","test_1") == "css_loadnade test_1");
Check(Arguments.Build("savenade","test_1 moje místo") == "css_savenade test_1 moje místo");
Check(Arguments.Build("importnade","test 1, -2, 3, 4, 5, 6") == "css_importnade test 1 -2 3 4 5 6");
foreach (string bad in new[] { "a;quit", "x\ny", "a\r", "x\"y", "x//y", "x|a", "", "    " })
    foreach (string cmd in new[] {"savenade","loadnade","importnade","back","throwindex","delay"})
        Check(Arguments.Build(cmd, bad) == null);
Check(Arguments.Build("rcon", "123") == null);
Check(Arguments.Build("throwindex", "1 0") == null);
Check(Arguments.Build("delay", "-2") == null);
Check(Arguments.Build("delay", "NaN") == null);
Check(Arguments.Build("importnade", "x 1 2") == null);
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
string ReadCfg(string filename) => File.ReadLines(Path.Combine(AppContext.BaseDirectory, filename))
    .Single(line => !line.StartsWith("//") && !string.IsNullOrWhiteSpace(line));
Check(ReadCfg("mzradio.cfg") == KeyHelp.Hold);
Check(ReadCfg("mzdefaults.cfg") == KeyHelp.Reset);
Check(KeyHelp.Hold.Length < 512);
var parts = KeyHelp.Hold.Split('"');
Check(parts.Length == 5 && parts[0] == "alias +mzr_hold " && parts[2] == "; alias -mzr_hold ");
Check(parts[4] == "; bind F6 +mzr_hold; -mzr_hold");
var held = parts[1].Split("; ");
var released = parts[3].Split("; ");
Check(held.Length == 11 && held[^1] == "css_mzhud");
Check(released.Length == 11 && released[^1] == "css_0");
for (int slot = 1; slot <= 10; slot++)
{
    int key = slot % 10;
    Check(held[slot - 1] == $"bind {key} css_{key}");
    Check(released[slot - 1] == $"bind {key} slot{slot}");
}
Check(!parts[1].Contains("slot"));
Check(KeyHelp.Reset == KeyHelp.Defaults + "; bind F6 css_mzhud");
var toggle = new Toggle();
// F6, spawn, own team, spawn #1. The very next F6 must open the menu.
Check(toggle.Run(config, "111"));
Check(toggle.Run(config, "0"));
Check(toggle.Run(config, "111", 2));
Check(toggle.Run(config, "F", 2));
for (int i = 0; i < config.Groups.Length; ++i)
{
    var items = config.Groups[i].Items;
    for (int j = 0; j < items.Length; ++j)
    {
        var path = (i + 1).ToString() + new string('9', j / 7) + (j % 7 + 1);
        var countOptions = items[j].Command switch
        {
            "spawn" or "ctspawn" => 5, "tspawn" => 64, "delay" => 8,
            "throwindex" or "back" => 15, _ => 0
        };
        if (countOptions == 0) Check(toggle.Run(config, path));
        for (int k = 0; k < countOptions; ++k)
            Check(toggle.Run(config, path + new string('9', k / 7) + (k % 7 + 1)));
    }
}
foreach (var path in new[] { "124", "1391", "13981", "1398814", "1285", "1821", "429984", "42998883",
    "449883", "54998883", "7987", "791", "16723", "2671", "0", "F", "12F", "1390", "5499F", "790" })
    Check(toggle.Run(config, path));
Check(toggle.Run(config, "11" + new string('9', 9) + new string('8', 10) + "4", 2));
var chat = Menu();
Check(chat.ChatLines().Count() == 6);
Check(chat.ChatLines().ElementAt(1).Contains("!2  Bots"));
Check(chat.ChatLines().ElementAt(4).Contains("!7  Sides & Others"));
Check(!chat.ChatLines().ElementAt(4).Contains("!8"));
Check(chat.ChatLines().Last().Trim() == "!0 Zavřít");
Check(chat.Press(7, 1).Action == Result.Refresh);
Check(chat.ChatLines().ElementAt(1).Contains("!1  .ct"));
Check(chat.ChatLines().Last().Contains("!8 Zpět"));
Check(chat.Press(9, 2).Action == Result.Refresh);
Check(chat.Press(1, 3) == (Result.Dispatch, "css_exitprac"));
var chatPages = new Radio(large, 0);
Check(chatPages.ChatLines().Last().Contains("!9"));
Check(chatPages.Press(9, 1).Action == Result.Refresh);
Check(chatPages.ChatLines().ElementAt(1).Contains("!1  Group 8"));
Check(!chatPages.ChatLines().Last().Contains("!9"));
var refresh = new HudRefresh();
var hud = Menu();
for (int tick = 0; tick < 64 * config.TimeoutSeconds; tick++)
{
    double now = tick / 64.0;
    if (refresh.Due(now)) refresh.Sent(now);
}
Check(refresh.Frames == 32 * config.TimeoutSeconds);
Check(!hud.Expired(config.TimeoutSeconds - 0.01));
Check(hud.Expired(config.TimeoutSeconds));
Check(hud.Html().Split("<font ").Length == hud.Html().Split("</font>").Length);
Check(hud.Html().Contains("Sides &amp; Others"));
Check(PracticeAccess.Read(null) == RadioMode.Unavailable);
Check(PracticeAccess.Read(new object()) == RadioMode.Unavailable);
var state = new ModeFixture();
Check(PracticeAccess.Read(state) == RadioMode.Match);
state.isPractice = true;
Check(PracticeAccess.Read(state) == RadioMode.Practice);
state.matchStarted = true;
Check(PracticeAccess.Read(state) == RadioMode.Match);
state.matchStarted = false;
state.isMatchLive = true;
Check(PracticeAccess.Read(state) == RadioMode.Match);
state.isMatchLive = false;
state.isPractice = false;
Check(PracticeAccess.Read(state) == RadioMode.Match);
var queue = new SelectionQueue();
Session User(int slot) => new(slot, slot + 100, slot + 200);
Check(!queue.Add(User(-1), "css_help", 0, 3));
Check(!queue.Add(User(64), "css_help", 0, 3));
for (int i = 0; i < 100000; ++i)
    if (queue.Add(User(i % 64), "css_spawn 2", 0, 3) != (i < 64))
        throw new Exception("Duplicate selection accepted or player skipped.");
Check(queue.Count == 64);
var delivered = new HashSet<int>();
for (int tick = 0; tick < 16; ++tick)
{
    queue.Drain(selection =>
    {
        Check(queue.Busy && !queue.Add(selection.Owner, "css_help", 0, 3));
        queue.Drain(_ => throw new Exception("Recursive dispatch"));
        Check(delivered.Add(selection.Owner.Slot));
        Check(selection.Valid(selection.Owner, 3, 0.9));
        Check(!selection.Valid(selection.Owner, 2, 0.9));
        Check(!selection.Valid(selection.Owner, 3, 1));
        Check(!selection.Valid(selection.Owner with { UserId = 999 }, 3, 0));
        Check(!selection.Valid(selection.Owner with { Handle = 999 }, 3, 0));
    });
    Check(delivered.Count == 4 * (tick + 1));
}
Check(!queue.Busy && queue.Count == 0);
queue.Add(User(0), "css_help", 0, 2);
queue.Cancel(0);
queue.Drain(_ => throw new Exception("Disconnected player"));
queue.Add(User(1), "css_exitprac", 0, 2);
queue.Add(User(2), "css_help", 0, 3);
int beforeChange = 0;
queue.Drain(_ => { beforeChange++; queue.Clear(); });
Check(beforeChange == 1 && queue.Count == 0);
queue.Add(User(0), "css_help", 0, 2);
try { queue.Drain(_ => throw new InvalidOperationException()); Check(false); }
catch (InvalidOperationException) { Check(!queue.Busy && queue.Count == 0); }
var limits = new InputLimit();
Check(limits.Allow(0, 0, 4));
for (int i = 0; i < 12; i++) Check(limits.Allow(0, 0.5));
Check(!limits.Allow(0, 0.99) && limits.Allow(1, 0.99));
Check(limits.Allow(0, 1, 8) && limits.Allow(0, 1, 8) && !limits.Allow(0, 1));
limits.Forget(0);
Check(limits.Allow(0, 1));
Check(Arguments.Build("delay", "60") == "css_delay 60");
Check(Arguments.Build("delay", "60.1") == null);
Check(Arguments.Build("throwindex", "1 2 3 4 5 6 7 8 9") == null);
Check(Arguments.Build("importnade", "x 9999999 1 2 3 4 5") == null);
var huge = new string('"', 42);
var many = Enumerable.Repeat(new Entry(huge, "help"), 35).ToArray();
var worst = new Radio(config with { Title = huge, Back = huge, Next = huge, Close = huge,
    Groups = Enumerable.Repeat(new Group(huge, many), 35).ToArray() }, 0);
worst.Press(1, 0);
worst.Press(9, 0);
Check(System.Text.Encoding.UTF8.GetByteCount(worst.Html()) <= 1000 && worst.Html().EndsWith("</font>"));
var file = Path.GetTempFileName();
try
{
    File.WriteAllText(file, json, new System.Text.UTF8Encoding(true));
    Check(Layout.FromFile(file).Groups.Length == 7);
    File.WriteAllBytes(file, new byte[1048577]);
    try { Layout.FromFile(file); Check(false); }
    catch (InvalidDataException) { Check(true); }
}
finally { File.Delete(file); }
Console.WriteLine($"Passed {count} checks.");

sealed class ModeFixture
{
    public bool isPractice;
    public bool matchStarted;
    public bool isMatchLive;
}

using System.Reflection;
using CounterStrikeSharp.API.Core.Plugin;
using CounterStrikeSharp.API.Core.Plugin.Host;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Menu;

namespace MatchZyRadio;

public sealed class Plugin : BasePlugin
{
    public override string ModuleName => "MatchZyRadio";
    public override string ModuleVersion => "0.1.2";
    public override string ModuleAuthor => "MatchZyRadio contributors";
    private Layout? layout;
    private static double Now => (double)System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
    private readonly SelectionQueue queue = new();
    private readonly InputLimit inputs = new();
    private IPlugin? practice;
    private bool inTick;
    private int sent, faults;
    private readonly Dictionary<int, Window> open = [];
    private readonly Dictionary<int, (Session Owner, string Name, double Until)> pending = [];

    // CounterStrikeSharp 1.0.381 has no public plugin manager accessor. Look up
    // the loaded context each time so a MatchZy reload cannot leave a stale instance.
    private static readonly FieldInfo? PluginManagerField =
        typeof(Application).GetField("_pluginManager", BindingFlags.Instance | BindingFlags.NonPublic);

    private static IPlugin? MatchZy()
    {
        if (PluginManagerField?.GetValue(Application.Instance) is not IPluginManager manager) return null;
        return manager.GetLoadedPlugins()
            .FirstOrDefault(c => c.State == PluginState.Loaded && c.Plugin?.GetType().FullName == "MatchZy.MatchZy")?.Plugin;
    }

    private static RadioMode Mode() => PracticeAccess.Read(MatchZy());

    private static bool Human(CCSPlayerController? player) =>
        player is { IsValid: true, Connected: PlayerConnectedState.Connected, IsBot: false, IsHLTV: false, UserId: not null };

    private static Session Identity(CCSPlayerController player) =>
        new(player.Slot, player.UserId!.Value, player.Handle);

    private bool CanUse(CCSPlayerController player, int cost = 1)
    {
        if (queue.Busy || !inputs.Allow(player.Slot, Now, cost)) return false;
        var mz = MatchZy();
        var mode = PracticeAccess.Read(mz);
        if (layout != null && mode == RadioMode.Practice && (practice == null || ReferenceEquals(mz, practice)))
        {
            practice = mz;
            return true;
        }
        CloseAll(true);
        player.PrintToChat(mode == RadioMode.Match
            ? " [MatchZyRadio] Rádio je dostupné jen v tréninku (.prac)."
            : " [MatchZyRadio] Rádio je vypnuté. Správce může ověřit mzradio_status.");
        return false;
    }

    private static SpawnCounts MapSpawns()
    {
        var mz = MatchZy();
        if (mz?.GetType().GetField("spawnsData")?.GetValue(mz) is System.Collections.IDictionary data &&
            data[(byte)3] is System.Collections.ICollection { Count: > 0 } ct &&
            data[(byte)2] is System.Collections.ICollection { Count: > 0 } t)
            return new(ct.Count, t.Count);
        static int[] Priorities(string entity) => Utilities.FindAllEntitiesByDesignerName<SpawnPoint>(entity)
            .Where(s => s.IsValid && s.Enabled).Select(s => (int)s.Priority).ToArray();
        return SpawnCounts.FromEnabled(Priorities("info_player_counterterrorist"), Priorities("info_player_terrorist"));
    }

    private void Dispatch(CCSPlayerController user, string command)
    {
        queue.Add(Identity(user), command, Now, user.TeamNum);
    }

    private void Send(Selection selection)
    {
        if (!SamePractice()) { CloseAll(true); return; }
        var user = Utilities.GetPlayerFromSlot(selection.Owner.Slot);
        if (user == null || !Human(user) || !selection.Valid(Identity(user), user.TeamNum, Now)) return;
        // MatchZy still checks the player's permissions. Never execute as server.
        user.PrintToChat($" [MatchZyRadio] Volba .{selection.Command[4..].Split(' ')[0]}");
        user.ExecuteClientCommandFromServer(selection.Command);
        sent++;
    }

    private bool SamePractice() => practice != null && ReferenceEquals(practice, MatchZy()) &&
        PracticeAccess.Read(practice) == RadioMode.Practice;

    private string Reload()
    {
        Layout next;
        try { next = Layout.FromFile(Path.Combine(ModuleDirectory, "menu.json")); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException
            or System.Text.Json.JsonException or ArgumentException)
        {
            return $"[MatchZyRadio] Reload failed ({ex.GetType().Name}). Check menu.json and run mzradio_reload. " +
                (layout == null ? "Radio disabled." : "Previous menu retained.");
        }
        CloseAll(true);
        layout = next;
        return $"[MatchZyRadio] Loaded {layout.Groups.Length} groups.";
    }

    public override void Load(bool hotReload)
    {
        Server.PrintToConsole(Reload() + "\n");
        foreach (var name in new[] { "css_mzmenu", "css_menu", "css_radio", "css_csmenu", "css_mzchat", "css_mzhud" })
            AddCommand(name, "Open MatchZyRadio", (player, _) =>
            {
                if (player != null && Human(player)) Open(player, name != "css_mzhud");
            });

        AddCommand("mzradio_status", "Show MatchZyRadio access state", (player, cmd) =>
        {
            if (player == null) cmd.ReplyToCommand($"[MatchZyRadio] enabled={layout != null} mode={Mode()} open={open.Count} pending={pending.Count} queued={queue.Count} sent={sent} faults={faults}");
        });
        AddCommand("mzradio_spawns", "Show MatchZy spawn counts", (player, cmd) =>
        {
            if (player != null) return;
            var counts = MapSpawns();
            cmd.ReplyToCommand($"[MatchZyRadio] {Server.MapName} CT={counts.CT} T={counts.T}");
        });
        AddCommand("css_mzarg", "Complete the selected MatchZy command", (player, cmd) =>
        {
            if (player == null || !Human(player)) return;
            if (!CanUse(player)) return;
            if (!pending.TryGetValue(player.Slot, out var request) || request.Owner != Identity(player) ||
                request.Until <= Now)
            {
                pending.Remove(player.Slot);
                player.PrintToChat(" [MatchZyRadio] Nejprve vyber příkaz v menu.");
                return;
            }
            var command = Arguments.Build(request.Name, cmd.ArgString);
            if (command == null)
            {
                player.PrintToChat($" [MatchZyRadio] Oprav vstup pro .{request.Name}. Použij /mzarg <{Arguments.Hint(request.Name)}>.");
                return;
            }
            pending.Remove(player.Slot);
            Dispatch(player, command);
        });

        AddCommand("css_mzbinds", "Show optional CS2 key bindings", (player, _) =>
        {
            if (player != null && (!Human(player) || !inputs.Allow(player.Slot, Now, 8))) return;
            void Line(string text)
            {
                if (player == null) Server.PrintToConsole(text + "\n");
                else player.PrintToConsole(text);
            }
            player?.PrintToChat(" [MatchZyRadio] V konzoli si ulož key_listboundkeys a pak vlož celý řádek začínající alias +mzr_hold.");
            Line("[MatchZyRadio] Přepíše horní čísla a F6 i pro jiné servery. Předem si ulož výpis key_listboundkeys.");
            Line("Drž F6 při výběru čísly. Po puštění se vrátí výchozí sloty. Po restartu hry vlož řádek znovu.");
            Line(KeyHelp.Hold);
            Line("Návrat k výchozím slotům a otevření HUD stiskem F6 bez čísel");
            Line(KeyHelp.Reset);
        });

        // CounterStrikeSharp handles css_1 through css_9 for the active menu.
        AddCommand("css_0", "Close MatchZyRadio", (player, _) =>
        {
            if (player is { IsValid: true } && open.TryGetValue(player.Slot, out var panel) && panel.IsCurrent(player))
            {
                Close(player.Slot);
                if (panel.ChatOnly) player.PrintToChat(" [MatchZyRadio] Menu zavřeno.");
            }
        });
        AddCommand("mzradio_reload", "Server console: reload menu.json", (player, command) =>
        {
            if (player != null) return;
            command.ReplyToCommand(Reload());
        });
        RegisterListener<Listeners.OnTick>(Tick);
        RegisterListener<Listeners.OnClientDisconnect>(slot =>
        {
            inputs.Forget(slot);
            queue.Cancel(slot);
            pending.Remove(slot);
            Close(slot, false);
        });
        RegisterListener<Listeners.OnMapEnd>(() => CloseAll(false));
    }

    private void Open(CCSPlayerController player, bool chatOnly)
    {
        if (!CanUse(player, 4) || layout == null) return;
        pending.Remove(player.Slot);
        queue.Cancel(player.Slot);
        Close(player.Slot, chatOnly);
        if (MenuManager.GetActiveMenu(player) != null)
        {
            player.PrintToChat(" [MatchZyRadio] Nejdřív zavři předchozí menu.");
            return;
        }
        var panel = new Window(this, player, Identity(player), new Radio(layout, Now), chatOnly);
        open[player.Slot] = panel;
        MenuManager.GetActiveMenus()[player.Handle] = panel;
        if (!chatOnly) player.PrintToChat(" [MatchZyRadio] Do chatu piš !1 až !7. Pro klávesy použij !mzbinds. Menu v chatu otevřeš přes !mzchat.");
        panel.Show(player);
    }

    private sealed class Window(Plugin owner, CCSPlayerController player, Session session, Radio model, bool chatOnly)
        : BaseMenuInstance(player, new ChatMenu("MatchZyRadio")), IMenuInstance
    {
        public readonly Session Owner = session;
        public readonly Radio Screen = model;
        public readonly bool ChatOnly = chatOnly;
        private string html = chatOnly ? "" : model.Html();
        private readonly HudRefresh refresh = new();
        public bool IsCurrent(CCSPlayerController user) =>
            Human(user) && Identity(user) == Owner &&
            owner.open.GetValueOrDefault(Owner.Slot) == this && MenuManager.GetActiveMenu(user) == this;

        public override void Display()
        {
            var user = Utilities.GetPlayerFromSlot(Owner.Slot);
            if (user != null && IsCurrent(user)) Show(user);
        }

        public void Show(CCSPlayerController user)
        {
            if (ChatOnly)
            {
                foreach (string line in Screen.ChatLines()) user.PrintToChat(line);
                return;
            }
            user.PrintToCenterHtml(html, 5);
            refresh.Sent(Now);
        }

        public void RefreshIfDue(CCSPlayerController user, double now)
        {
            if (!ChatOnly && refresh.Due(now)) Show(user);
        }

        void IMenuInstance.OnKeyPress(CCSPlayerController user, int key)
        {
            if (!IsCurrent(user) || !owner.CanUse(user)) return;
            var (result, command) = Screen.Press(key, Now, user.TeamNum, MapSpawns);
            if (result == Result.NoSpawns)
            {
                user.PrintToChat(" [MatchZyRadio] Pro tuto stranu není dostupný spawn. Zkontroluj tým nebo vyber jinou stranu.");
                return;
            }
            if (result == Result.Ignore)
            {
                user.PrintToChat(" [MatchZyRadio] Tato volba na stránce není.");
                return;
            }
            if (result == Result.Refresh)
            {
                if (!ChatOnly) html = Screen.Html();
                Show(user);
                return;
            }
            owner.Close(user.Slot);
            if (ChatOnly && result == Result.Close) user.PrintToChat(" [MatchZyRadio] Menu zavřeno.");
            if (command == null) return;
            if (result == Result.Prompt)
            {
                owner.pending[user.Slot] = (Owner, command, Now + 60);
                user.PrintToChat($" [MatchZyRadio] .{command} • Pusť F6 a do 60 s napiš do chatu /mzarg <{Arguments.Hint(command)}>.");
            }
            else if (result == Result.Dispatch) owner.Dispatch(user, command);
        }
    }

    private void Tick()
    {
        if (inTick || layout == null) return;
        if (open.Count == 0 && pending.Count == 0 && queue.Count == 0)
        {
            practice = null;
            return;
        }
        inTick = true;
        try
        {
            if (!SamePractice()) { CloseAll(true); return; }
            double now = Now;
            foreach (var (slot, request) in pending)
                if (now >= request.Until) pending.Remove(slot);
            foreach (var (slot, panel) in open)
            {
                var player = Utilities.GetPlayerFromSlot(slot);
                if (player == null || !panel.IsCurrent(player)) Close(slot, false);
                else if (panel.Screen.Expired(now)) Close(slot);
                else panel.RefreshIfDue(player, now);
            }
            queue.Drain(Send);
        }
        catch (Exception ex)
        {
            // Do not retry a failing action on every server tick.
            faults++;
            layout = null;
            CloseAll(false);
            Server.PrintToConsole($"[MatchZyRadio] Disabled after {ex.GetType().Name} in Tick. Check logs before mzradio_reload.\n");
        }
        finally { inTick = false; }
    }

    private void Close(int slot, bool clear = true)
    {
        if (!open.Remove(slot, out var panel)) return;
        var menus = MenuManager.GetActiveMenus();
        if (menus.GetValueOrDefault(panel.Owner.Handle) != panel) return;
        menus.Remove(panel.Owner.Handle);
        if (!clear || panel.ChatOnly) return;
        var user = Utilities.GetPlayerFromSlot(slot);
        if (user != null && Human(user) && Identity(user) == panel.Owner)
            user.PrintToCenterHtml(" ", 1);
    }

    private void CloseAll(bool clear)
    {
        practice = null;
        pending.Clear();
        queue.Clear();
        if (!clear) inputs.Clear();
        foreach (var slot in open.Keys) Close(slot, clear);
    }

    public override void Unload(bool hotReload) => CloseAll(false);
}

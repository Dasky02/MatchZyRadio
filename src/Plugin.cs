using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Menu;

namespace MatchZyRadio;

public sealed class Plugin : BasePlugin
{
    public override string ModuleName => "MatchZyRadio";
    public override string ModuleVersion => "0.1.1";
    public override string ModuleAuthor => "MatchZyRadio contributors";
    private Layout layout = null!;
    private readonly Dictionary<int, Window> open = [];
    private Layout ReadConfig() => Layout.Read(File.ReadAllText(Path.Combine(ModuleDirectory, "menu.json")));

    public override void Load(bool hotReload)
    {
        layout = ReadConfig();
        foreach (var name in new[] { "css_mzmenu", "css_menu", "css_radio" })
            AddCommand(name, "Open MatchZyRadio", (player, _) =>
            {
                if (player is { IsValid: true, IsBot: false, IsHLTV: false }) Open(player);
            });

        AddCommand("css_mzbinds", "Show optional CS2 key bindings", (player, _) =>
        {
            if (player is { IsValid: false } or { IsBot: true } or { IsHLTV: true }) return;
            void Line(string text)
            {
                if (player == null) Server.PrintToConsole(text + "\n");
                else player.PrintToConsole(text);
            }
            player?.PrintToChat(" [MatchZyRadio] Otevři konzoli. Zkopíruj jen požadovaný řádek. Původní bindy si nejdřív ulož.");
            Line("[MatchZyRadio] Volitelné. Příkazy přepíšou nastavení i pro jiné servery. Původní bindy vypíše key_listboundkeys.");
            Line("Otevření menu přes F6 (původní akci zjistíš příkazem bind F6)");
            Line(KeyHelp.Open);
            Line("Čísla 1 až 0 pro volby i přepínání slotů");
            Line(KeyHelp.Numbers);
            Line("Obnovení výchozích slotů čísel bez vlastních úprav");
            Line(KeyHelp.Defaults);
        });

        // CounterStrikeSharp handles css_1 through css_9 for the active menu.
        AddCommand("css_0", "Close MatchZyRadio", (player, _) =>
        {
            if (player is { IsValid: true } && open.TryGetValue(player.Slot, out var panel) && panel.IsCurrent(player))
                Close(player.Slot);
        });
        AddCommand("mzradio_reload", "Server console: reload menu.json", (player, command) =>
        {
            if (player != null) return;
            try
            {
                var next = ReadConfig();
                CloseAll();
                layout = next;
                command.ReplyToCommand($"[MatchZyRadio] Loaded {layout.Groups.Length} groups.");
            }
            catch (Exception ex) { command.ReplyToCommand($"[MatchZyRadio] Reload failed: {ex.Message}"); }
        });
        RegisterListener<Listeners.OnTick>(Tick);
        RegisterListener<Listeners.OnClientDisconnect>(slot => Close(slot, false));
        RegisterListener<Listeners.OnMapEnd>(CloseAll);
        RegisterEventHandler<EventRoundStart>((_, _) => { CloseAll(); return HookResult.Continue; });
    }

    private void Open(CCSPlayerController player)
    {
        if (player.UserId is not int uid) return;
        if (!AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "MatchZy"))
        {
            player.PrintToChat(" [MatchZyRadio] MatchZy není načtený. Zkontrolujte jeho instalaci.");
            return;
        }
        Close(player.Slot, false);
        MenuManager.CloseActiveMenu(player);
        var panel = new Window(this, player, uid, new Radio(layout, Server.TickedTime));
        open[player.Slot] = panel;
        MenuManager.GetActiveMenus()[player.Handle] = panel;
        player.PrintToChat(" [MatchZyRadio] V chatu použij !1 až !7, !8 zpět, !9 dál, !0 zavřít. Nastavení F6 a čísel najdeš přes !mzbinds.");
        panel.Display();
    }

    private sealed class Window(Plugin owner, CCSPlayerController player, int uid, Radio model)
        : BaseMenuInstance(player, new ChatMenu("MatchZyRadio")), IMenuInstance
    {
        public readonly nint OwnerHandle = player.Handle;
        public readonly int UserId = uid;
        public readonly Radio Screen = model;
        private string html = model.Html();
        public bool IsCurrent(CCSPlayerController user) =>
            user.IsValid && user.UserId == UserId && user.Handle == OwnerHandle &&
            owner.open.GetValueOrDefault(user.Slot) == this && MenuManager.GetActiveMenu(user) == this;

        public override void Display() => Player.PrintToCenterHtml(html);

        void IMenuInstance.OnKeyPress(CCSPlayerController user, int key)
        {
            if (!IsCurrent(user)) return;
            var (result, command) = Screen.Press(key, Server.TickedTime);
            if (result == Result.Ignore) return;
            if (result == Result.Refresh)
            {
                html = Screen.Html();
                Display();
                return;
            }
            owner.Close(user.Slot);
            if (result != Result.Dispatch || command == null) return;
            // Keep the original player context. MatchZy checks roles and current mode.
            user.PrintToChat($" [MatchZyRadio] Volba .{command[4..]}");
            user.ExecuteClientCommandFromServer(command);
        }
    }

    private void Tick()
    {
        if (open.Count == 0) return;
        foreach (var (slot, panel) in open.ToArray())
        {
            if (!panel.IsCurrent(panel.Player)) Close(slot, false);
            else if (panel.Screen.Expired(Server.TickedTime)) Close(slot);
            else panel.Display();
        }
    }

    private void Close(int slot, bool clear = true)
    {
        if (!open.Remove(slot, out var panel)) return;
        var menus = MenuManager.GetActiveMenus();
        if (menus.GetValueOrDefault(panel.OwnerHandle) != panel) return;
        menus.Remove(panel.OwnerHandle);
        if (clear && panel.Player.IsValid && panel.Player.UserId == panel.UserId) panel.Player.PrintToCenterHtml(" ", 1);
    }

    private void CloseAll()
    {
        foreach (var slot in open.Keys.ToArray()) Close(slot);
    }

    public override void Unload(bool hotReload) => CloseAll();
}

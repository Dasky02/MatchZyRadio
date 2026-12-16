namespace MatchZyRadio;

internal readonly record struct Session(int Slot, int UserId, nint Handle);
internal readonly record struct Selection(Session Owner, string Command, double Until, int Team)
{
    public bool Valid(Session current, int team, double now) =>
        current == Owner && now < Until && (Team == 0 || Team == team);
}

// Only the game thread touches this queue. Never wait, retry, or call a
// command handler while handling a menu key. A slot can hold one selection.
internal sealed class SelectionQueue
{
    private readonly Dictionary<int, Selection> entries = [];
    public int Count => entries.Count;
    public bool Busy { get; private set; }
    public bool Add(Session player, string command, double now, int team) =>
        !Busy && player.Slot is >= 0 and < 64 &&
        entries.TryAdd(player.Slot, new(player, command, now + 1,
            command.StartsWith("css_spawn ", StringComparison.Ordinal) ? team : 0));
    public void Cancel(int slot) => entries.Remove(slot);
    public void Clear() => entries.Clear();

    public void Drain(Action<Selection> send)
    {
        if (Busy || Count == 0) return;
        Busy = true;
        try
        {
            int budget = 4;
            // .NET 8 allows Remove/Clear during dictionary enumeration.
            // A disconnect or map change inside send can cancel the rest.
            foreach (var (slot, selection) in entries)
            {
                entries.Remove(slot);
                send(selection);
                if (--budget == 0) break;
            }
        }
        finally { Busy = false; }
    }
}

internal sealed class InputLimit
{
    private readonly Dictionary<int, (double Start, int Used)> windows = [];
    public void Forget(int slot) => windows.Remove(slot);
    public void Clear() => windows.Clear();
    public bool Allow(int slot, double now, int cost = 1)
    {
        if (slot is < 0 or >= 64) return false;
        if (!windows.TryGetValue(slot, out var w) || now - w.Start >= 1)
            w = (now, 0);
        if (w.Used + cost > 16) return false;
        windows[slot] = (w.Start, w.Used + cost);
        return true;
    }
}

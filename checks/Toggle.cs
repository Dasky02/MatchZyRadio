using MatchZyRadio;

// Small interpreter for the alias/bind subset used by mztoggle.cfg.
// Test the actual shipped file against the same menu model as the plugin.
internal sealed class Toggle
{
    private readonly Dictionary<string, string> binds = [];
    private readonly Dictionary<string, string> aliases = [];
    private readonly List<string> sent = [];

    public Toggle()
    {
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "mztoggle.cfg")))
        {
            if (line.Length == 0 || line.StartsWith("//")) continue;
            if (line.Length >= 512) throw new InvalidDataException(line);
            if (line.StartsWith("alias ") && line.Contains('"'))
            {
                var parts = line.Split('"');
                if (parts.Length != 3 || parts[2] != "") throw new InvalidDataException(line);
                aliases.Add(parts[0].Split(' ')[1], parts[1]);
            }
            else Execute(line);
        }
        if (sent.Count != 0) throw new InvalidDataException("Config sent a command on load");
    }

    private void Execute(string script, int depth = 0)
    {
        if (depth > 10) throw new InvalidDataException("Recursive alias");
        foreach (string command in script.Split("; "))
        {
            switch (command.Split(' '))
            {
                case ["bind", var key, var action]: binds[key] = action; break;
                case ["alias", var alias, var target]: aliases[alias] = target; break;
                default:
                    if (aliases.TryGetValue(command, out var nested)) Execute(nested, depth + 1);
                    else sent.Add(command);
                    break;
            }
        }
    }

    private void Press(string key, string expected)
    {
        sent.Clear();
        Execute(binds[key]);
        if (sent.Count != 1 || sent[0] != expected)
            throw new InvalidDataException($"Key {key}: expected {expected}, got {string.Join(", ", sent)}");
    }

    private void CheckSlots()
    {
        for (int i = 1; i <= 10; ++i) Press((i % 10).ToString(), $"slot{i}");
        if (binds["F6"] != "mzr_on") throw new InvalidDataException("F6 was not restored");
    }

    public bool Run(Layout layout, string path, int team = 3)
    {
        CheckSlots();
        Press("F6", "css_mzhud");
        var menu = new Radio(layout, 0);
        Result result = Result.Refresh;
        foreach (char key in path)
        {
            if (result is not (Result.Refresh or Result.Ignore)) return false;
            int digit = key == 'F' ? 0 : key - '0';
            Press(key == 'F' ? "F6" : key.ToString(), $"css_{digit}");
            result = menu.Press(digit, 1, team, () => new SpawnCounts(5, 64)).Action;
            if (result is Result.Refresh or Result.Ignore && binds["F6"] != "mzr_off")
                throw new InvalidDataException($"Exited early on {path}, key {key}");
        }
        CheckSlots();
        return result is Result.Dispatch or Result.Prompt or Result.Close;
    }
}

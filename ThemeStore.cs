using System.Text.Json;

namespace MoonTodo;

public sealed record ColorTheme(
    Guid Id, string Name, string BoardBackground, string BoardBorder, string TaskBackground,
    string TaskBorder, string Accent, string Completion, string Tint)
{
    public static readonly ColorTheme Dark = new(Guid.Empty, "Dark Mode",
        "#0d1117", "#30363d", "#161b22", "#30363d", "#58a6ff", "#3fb950", "#254e77");

    public static string ValidateColor(string? color, string fallback) =>
        color is { Length: 7 } && color[0] == '#' && color.Skip(1).All(Uri.IsHexDigit) ? color : fallback;

    public bool HasValidColors() =>
        new[] { BoardBackground, BoardBorder, TaskBackground, TaskBorder, Accent, Completion, Tint }
            .All(color => ValidateColor(color, "") != "");
}

public sealed class ThemeStore(IWebHostEnvironment environment, IConfiguration configuration)
{
    private readonly string path = configuration["MOON_TODO_THEMES"] ??
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(configuration["MOON_TODO_DATA"] ??
            Path.Combine(environment.ContentRootPath, "App_Data", "boards.json")))!, "themes.json");
    private readonly object gate = new();
    private List<ColorTheme>? themes;

    public ColorTheme[] List()
    {
        lock (gate) return [.. Read()];
    }

    public ColorTheme Find(Guid id)
    {
        lock (gate)
        {
            var current = Read();
            return current.Find(theme => theme.Id == id) ?? current[0];
        }
    }

    public void Save(ColorTheme theme, ColorTheme? original)
    {
        lock (gate)
        {
            var next = Read().ToList();
            var index = next.FindIndex(item => item.Id == theme.Id);
            var current = index < 0 ? null : next[index];
            if (current != original)
                throw new InvalidOperationException("This theme changed. Reopen it and try again.");
            if (theme.Name.Trim().Length is 0 or > 100 || !theme.HasValidColors())
                throw new InvalidOperationException("Enter a name and a valid color for every field.");
            if (next.Any(item => item.Id != theme.Id && item.Name.Equals(theme.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A theme with that name already exists.");
            if (index < 0) next.Add(theme);
            else next[index] = theme;
            Write(next);
        }
    }

    public void Delete(ColorTheme original)
    {
        lock (gate)
        {
            var next = Read().ToList();
            if (next.Count == 1) throw new InvalidOperationException("Keep at least one theme.");
            if (!next.Remove(original))
                throw new InvalidOperationException("This theme changed. Reopen it and try again.");
            Write(next);
        }
    }

    private List<ColorTheme> Read()
    {
        if (themes is not null) return themes;
        if (!File.Exists(path)) return themes = Presets();
        themes = JsonSerializer.Deserialize<List<ColorTheme>>(File.ReadAllText(path));
        return themes is { Count: > 0 } ? themes : throw new InvalidDataException("Invalid theme data.");
    }

    private void Write(List<ColorTheme> next)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(next));
        File.Move(temporary, path, overwrite: true);
        themes = next;
    }

    private static List<ColorTheme> Presets()
    {
        // Keep preset IDs stable so saved boards keep their selection across upgrades.
        (string Name, string Hue, string Accent, string Completion)[] palettes =
        [
            ("Dark Blue", "#164680", "#69a9ff", "#47cbd6"),
            ("Pink and Purple", "#a3348b", "#ff8fc9", "#c89dff"),
            ("Arctic Night", "#3284a8", "#a3e9ff", "#6ae0b3"),
            ("Aubergine", "#634581", "#c8a9ff", "#f0acda"),
            ("Black Cherry", "#8d2846", "#ff829c", "#e7aa81"),
            ("Blue Hour", "#465fa3", "#9aaeff", "#86dbff"),
            ("Blueberry", "#5256a2", "#a6afff", "#c4a0ee"),
            ("Bordeaux", "#782338", "#f199a6", "#dfb277"),
            ("Botanical", "#34744e", "#86dda4", "#c2d877"),
            ("Brass", "#826627", "#ecc46b", "#aaca82"),
            ("Cedar", "#765136", "#e8ac81", "#a9c185"),
            ("Coffee", "#784b35", "#e3aa78", "#d9c895"),
            ("Copper", "#a44d35", "#ffa47d", "#f2cb80"),
            ("Coral Dusk", "#a24a57", "#ff9d96", "#efbd75"),
            ("Deep Forest", "#275944", "#75cc9d", "#b8dd8b"),
            ("Desert Sky", "#7d5a48", "#f1b58b", "#80cedb"),
            ("Electric Lime", "#64742e", "#c9ef67", "#87e8ae"),
            ("Ember", "#a03e2e", "#ff9569", "#f9c95b"),
            ("Fig", "#75435d", "#dd9ebe", "#c3b4ec"),
            ("Glacier", "#3c6d8d", "#8ed9ff", "#a8efdb"),
            ("Grape Soda", "#7551b4", "#cfabff", "#f69cda"),
            ("Indigo Ink", "#43418a", "#a5a0ff", "#77d5cc"),
            ("Jade", "#2c7d68", "#7be0bc", "#aee795"),
            ("Lagoon", "#296c7b", "#6ad7e5", "#89e7b5"),
            ("Lavender Smoke", "#69617b", "#d1bbee", "#edbcd3"),
            ("Lilac Fog", "#7b589c", "#d8b5f7", "#97dbd0"),
            ("Midnight Rose", "#8a396b", "#f59aca", "#beabf6"),
            ("Mint Chip", "#427861", "#8ce8bf", "#bdeca5"),
            ("Moss", "#62733f", "#b3cc85", "#91d29d"),
            ("Mulberry", "#7e3767", "#dd93c9", "#f0a996"),
            ("Nebula", "#494b97", "#a2aaff", "#f29de5"),
            ("Ocean Floor", "#215a80", "#77c5f3", "#7cdebd"),
            ("Olive Grove", "#6e7137", "#cbd27e", "#a2d993"),
            ("Peach Night", "#a26351", "#ffb59d", "#f4d985"),
            ("Pine Needle", "#376448", "#8ccfa0", "#a6d9cd"),
            ("Plum Velvet", "#613d74", "#cba0e6", "#edabc5"),
            ("Raincloud", "#456577", "#94c7e0", "#9bd5c3"),
            ("Saffron", "#9b6b27", "#f1bd5f", "#e8df8f"),
            ("Sea Glass", "#387976", "#80dfd7", "#a4e7a4"),
            ("Slate Blue", "#4c6589", "#a8c7f1", "#98dacc"),
            ("Twilight", "#604879", "#c9a6e5", "#96bcff"),
            ("Wild Heather", "#815579", "#e4acd7", "#b8d5a6")
        ];
        List<ColorTheme> result = [ColorTheme.Dark];
        for (var index = 0; index < palettes.Length; index++)
        {
            var (name, hue, accent, completion) = palettes[index];
            var id = Guid.Parse($"67d0134b-3022-4c48-8921-{index + 1:x12}");
            result.Add(new(id, name, Blend(hue, 25), Blend(hue, 72), Blend(hue, 38),
                Blend(hue, 72), accent, completion, hue));
        }
        return result;
    }

    private static string Blend(string hue, int percent)
    {
        var rgb = Convert.ToInt32(hue[1..], 16);
        int Mix(int shift, int basis) => (basis * (100 - percent) + ((rgb >> shift) & 255) * percent) / 100;
        return $"#{Mix(16, 10):x2}{Mix(8, 13):x2}{Mix(0, 20):x2}";
    }
}

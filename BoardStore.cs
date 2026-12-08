using System.Text.Json;

namespace MoonTodo;

public sealed record Todo(string Title, string Notes, bool Done, string Color, string Border, bool? CustomColors = null, bool? CustomBorder = null);
public sealed record BoardImage(string ContentType, byte[] Bytes);
public sealed record Board(Guid Id, string Name, string Color, string Border, Todo?[] Tasks, BoardImage? Image = null, Guid ThemeId = default, bool? CustomColors = null)
{
    public const int Capacity = 9;
    public const string DefaultBorder = "#30363d";
    public const string DefaultSurface = "#161b22";
    public static Board Create(string name) =>
        new(Guid.NewGuid(), name, "#0d1117", DefaultBorder, new Todo?[Capacity]);
}

public sealed class BoardStore(IWebHostEnvironment environment, IConfiguration configuration)
{
    private readonly string path = configuration["MOON_TODO_DATA"]
        ?? Path.Combine(environment.ContentRootPath, "App_Data", "boards.json");
    private readonly object gate = new();
    private List<Board>? boards;

    private List<Board> Read()
    {
        if (boards is not null) return boards;
        if (File.Exists(path))
            return boards = JsonSerializer.Deserialize<List<Board>>(File.ReadAllText(path))
                ?? throw new InvalidDataException("Invalid board data.");

        var initial = Board.Create("My board");
        return Commit([initial]);
    }

    private List<Board> Commit(List<Board> next)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(next));
        File.Move(temporary, path, overwrite: true);
        return boards = next;
    }

    public Board[] List()
    {
        lock (gate) return [.. Read()];
    }

    public Board? Find(Guid id)
    {
        lock (gate) return Read().Find(board => board.Id == id);
    }

    public Board Add(string name, Guid themeId = default)
    {
        lock (gate)
        {
            var board = Board.Create(name) with { ThemeId = themeId };
            Commit([.. Read(), board]);
            return board;
        }
    }

    public void Update(Guid id, Func<Board, Board> update)
    {
        lock (gate)
        {
            var current = Read();
            var index = current.FindIndex(board => board.Id == id);
            if (index < 0) throw new InvalidOperationException("This board was deleted.");
            List<Board> next = [.. current];
            next[index] = update(current[index]);
            Commit(next);
        }
    }

    public void Delete(Guid id)
    {
        lock (gate) Commit(Read().FindAll(board => board.Id != id));
    }
}

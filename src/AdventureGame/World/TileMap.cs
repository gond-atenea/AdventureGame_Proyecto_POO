using System.Reflection;

namespace AdventureGame;

/// <summary>Rectángulo de cuadros (inclusive) que ocupa una sala dentro del plano.</summary>
public readonly record struct TileRect(int X0, int Y0, int X1, int Y1)
{
    public bool Contains(int x, int y) => x >= X0 && x <= X1 && y >= Y0 && y <= Y1;

    public (int X, int Y) Center => ((X0 + X1) / 2, (Y0 + Y1) / 2);
}

/// <summary>
/// Plano del calabozo cargado desde un archivo de texto:
///   0 = piso, 1 = pared, 2 = entrada. Los valores van separados por comas, una fila por línea.
/// Solo describe la forma del calabozo; las reglas del juego siguen viviendo en Room y Exit.
/// </summary>
public sealed class TileMap
{
    public const int Floor = 0;
    public const int Wall = 1;
    public const int Entrance = 2;

    private const string ResourceName = "AdventureGame.Data.dungeon-map.txt";

    private readonly int[,] _tiles;

    private TileMap(int[,] tiles)
    {
        _tiles = tiles;
        Width = tiles.GetLength(0);
        Height = tiles.GetLength(1);
    }

    public int Width { get; }

    public int Height { get; }

    public int this[int x, int y] => _tiles[x, y];

    public bool IsInside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    public bool IsWalkable(int x, int y) => IsInside(x, y) && _tiles[x, y] != Wall;

    public static TileMap Parse(string text)
    {
        List<int[]> rows = text
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(ParseRow)
            .ToList();

        if (rows.Count == 0)
            throw new FormatException("The map is empty.");

        int width = rows[0].Length;
        if (rows.Any(r => r.Length != width))
            throw new FormatException("Every row of the map must have the same number of tiles.");

        var tiles = new int[width, rows.Count];
        for (int y = 0; y < rows.Count; y++)
        for (int x = 0; x < width; x++)
            tiles[x, y] = rows[y][x];

        return new TileMap(tiles);
    }

    /// <summary>Carga el plano incluido dentro del programa (Data/dungeon-map.txt).</summary>
    public static TileMap LoadDefault()
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded map '{ResourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return Parse(reader.ReadToEnd());
    }

    private static int[] ParseRow(string line) =>
        line.Split(',').Select(cell =>
        {
            if (!int.TryParse(cell.Trim(), out int value) || value is < Floor or > Entrance)
                throw new FormatException($"Invalid map tile '{cell}'. Use 0 (floor), 1 (wall) or 2 (entrance).");
            return value;
        }).ToArray();
}

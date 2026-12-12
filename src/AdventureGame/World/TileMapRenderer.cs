using System.Text;

namespace AdventureGame;

/// <summary>
/// BONO — dibuja el plano del calabozo (TileMap). Cada cuadro ocupa 2 caracteres:
///
///   []  pared          (dos espacios) piso           ..  piso de una sala oscura sin iluminar
///   PL  tú             ::  puerta cerrada             <>  entrada/salida del calabozo
///   LA SW PO KE CH $$ LV GO go   objetos y criaturas (MapTile de cada clase)
///
/// Hay "niebla de guerra": solo se dibuja lo que el jugador ya exploró.
///   - Las salas visitadas se dibujan completas (paredes y piso).
///   - Un pasillo se dibuja si conecta con una sala visitada y su salida está habilitada:
///     el pasaje oculto de la palanca no aparece hasta que se acciona.
///   - El contenido solo aparece en salas vistas con luz; el Grue nunca aparece.
///
/// Dos modos: una VENTANA alrededor del jugador (mapa automático al moverse) o el plano COMPLETO
/// del calabozo (comando MAP). En el plano completo se ven todas las paredes y pisos, pero los objetos
/// y criaturas solo en salas ya vistas con luz, y el pasaje oculto parece pared hasta usar la palanca.
/// </summary>
public static class TileMapRenderer
{
    /// <summary>Cuadros visibles a cada lado del jugador en el modo ventana.</summary>
    public const int ViewRadiusX = 15;
    public const int ViewRadiusY = 7;

    private const string WallTile = "[]";
    private const string FloorTile = "  ";
    private const string DarkFloorTile = "..";
    private const string ClosedDoorTile = "::";
    private const string ExitTile = "<>";
    private const string PlayerTile = "PL";

    public const string Legend =
        "Leyenda: PL tú   [] pared   .. oscuro   :: puerta cerrada   <> salida de la mazmorra\n"
      + "         LA lámpara  SW espada  PO poción  KE llave  CH cofre  $$ tesoro  LV palanca  GO goblin";

    /// <param name="fullMap">true = el plano completo (MAP); false = ventana alrededor del jugador.</param>
    public static string Render(Dungeon dungeon, Player player, bool fullMap = false)
    {
        TileMap map = dungeon.TileMap ?? throw new InvalidOperationException("This dungeon has no tile map.");
        var layout = new Layout(map, dungeon);
        var canvas = new string?[map.Width, map.Height];
        (int X, int Y) playerTile = default;

        // 0) Solo para MAP: el plano completo. Las paredes y los pisos se ven aunque no se hayan explorado,
        //    pero un pasaje oculto se dibuja como pared hasta que la palanca lo abre.
        if (fullMap)
            DrawWholePlan(map, layout, canvas);

        // 1) Salas visitadas: piso y paredes.
        foreach (Room room in dungeon.Rooms.Where(player.HasVisited))
        {
            TileRect area = room.Area!.Value;
            string floor = player.HasSeen(room) ? FloorTile : DarkFloorTile;
            for (int y = area.Y0 - 1; y <= area.Y1 + 1; y++)
            for (int x = area.X0 - 1; x <= area.X1 + 1; x++)
            {
                if (!map.IsInside(x, y)) continue;
                if (area.Contains(x, y))
                    canvas[x, y] = map[x, y] == TileMap.Wall ? WallTile : floor;
                else if (map[x, y] == TileMap.Wall)
                    canvas[x, y] = WallTile;
            }
        }

        // 2) Pasillos conocidos (con sus paredes) y puertas.
        foreach (Corridor corridor in layout.Corridors.Where(c => c.IsVisibleTo(player)))
        {
            foreach ((int x, int y) in corridor.Tiles)
            {
                canvas[x, y] = map[x, y] == TileMap.Entrance ? ExitTile : FloorTile;
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (map.IsInside(x + dx, y + dy) && map[x + dx, y + dy] == TileMap.Wall)
                        canvas[x + dx, y + dy] = WallTile;
            }

            if (corridor.Exit?.Door is { IsOpen: false })
            {
                (int dx, int dy) = corridor.DoorTile;
                canvas[dx, dy] = ClosedDoorTile;
            }
        }

        // 3) Contenido de las salas y el jugador.
        foreach (Room room in dungeon.Rooms.Where(player.HasVisited))
        {
            var tiles = new List<string>();
            if (room == player.CurrentRoom)
                tiles.Add(PlayerTile);
            if (player.HasSeen(room))
                tiles.AddRange(VisibleTiles(room));

            using IEnumerator<(int X, int Y)> spots = FreeSpots(map, room.Area!.Value).GetEnumerator();
            foreach (string tile in tiles)
            {
                if (!spots.MoveNext()) break;
                canvas[spots.Current.X, spots.Current.Y] = tile;
                if (tile == PlayerTile && room == player.CurrentRoom)
                    playerTile = spots.Current;
            }
        }

        (int x0, int y0, int x1, int y1) = fullMap
            ? (0, 0, map.Width - 1, map.Height - 1)
            : Window(playerTile, map);
        return Compose(canvas, x0, y0, x1, y1, player);
    }

    /// <summary>Dibuja todo el plano: paredes, pisos de las salas, pasillos habilitados y puertas cerradas.</summary>
    private static void DrawWholePlan(TileMap map, Layout layout, string?[,] canvas)
    {
        for (int y = 0; y < map.Height; y++)
        for (int x = 0; x < map.Width; x++)
            canvas[x, y] = map[x, y] == TileMap.Wall ? WallTile : FloorTile;

        foreach (Corridor corridor in layout.Corridors)
        {
            bool hidden = corridor.Rooms.Count == 2 && corridor.Exit is not { IsEnabled: true };
            foreach ((int x, int y) in corridor.Tiles)
                canvas[x, y] = hidden ? WallTile : map[x, y] == TileMap.Entrance ? ExitTile : FloorTile;

            if (!hidden && corridor.Exit?.Door is { IsOpen: false })
            {
                (int dx, int dy) = corridor.DoorTile;
                canvas[dx, dy] = ClosedDoorTile;
            }
        }
    }

    private static IEnumerable<string> VisibleTiles(Room room) =>
        room.Items.Cast<GameObject>()
            .Concat(room.Objects)
            .Concat(room.Creatures.Where(c => c.IsVisible))
            .Select(o => o.MapTile)
            .Where(t => t is not null)
            .Select(t => t!);

    /// <summary>Cuadros de piso de la sala, del centro hacia afuera, dejando un espacio entre símbolos.</summary>
    private static IEnumerable<(int X, int Y)> FreeSpots(TileMap map, TileRect area)
    {
        (int cx, int cy) = area.Center;
        return Enumerable.Range(area.Y0, area.Y1 - area.Y0 + 1)
            .SelectMany(y => Enumerable.Range(area.X0, area.X1 - area.X0 + 1).Select(x => (X: x, Y: y)))
            .Where(p => map[p.X, p.Y] == TileMap.Floor && (p.X - cx) % 2 == 0)
            .OrderBy(p => Math.Abs(p.Y - cy) * 3 + Math.Abs(p.X - cx))
            .ThenBy(p => p.Y).ThenBy(p => p.X);
    }

    /// <summary>Ventana de (2*ViewRadiusX+1) x (2*ViewRadiusY+1) cuadros centrada en el jugador.</summary>
    private static (int, int, int, int) Window((int X, int Y) center, TileMap map)
    {
        int width = 2 * ViewRadiusX + 1, height = 2 * ViewRadiusY + 1;
        int x0 = Math.Clamp(center.X - ViewRadiusX, 0, Math.Max(0, map.Width - width));
        int y0 = Math.Clamp(center.Y - ViewRadiusY, 0, Math.Max(0, map.Height - height));
        return (x0, y0, Math.Min(map.Width - 1, x0 + width - 1), Math.Min(map.Height - 1, y0 + height - 1));
    }

    private static string Compose(string?[,] canvas, int x0, int y0, int x1, int y1, Player player)
    {
        var text = new StringBuilder();
        string carried = player.Inventory.IsEmpty
            ? "nada"
            : string.Join(" ", player.Inventory.Items.Select(i => i.MapTile?.Trim()).Where(t => t is not null));
        text.AppendLine($"Sala: {player.CurrentRoom.Name}   Salud: {player.Condition.ToSpanish()}   Llevas: {carried}");

        for (int y = y0; y <= y1; y++)
        {
            var line = new StringBuilder();
            for (int x = x0; x <= x1; x++)
                line.Append(canvas[x, y] ?? "  ");
            text.AppendLine(line.ToString().TrimEnd());
        }

        text.Append(Legend);
        return text.ToString();
    }

    /// <summary>Un pasillo: cuadros de piso fuera de las salas, conectados entre sí.</summary>
    internal sealed class Corridor
    {
        public List<(int X, int Y)> Tiles { get; } = new();

        public HashSet<Room> Rooms { get; } = new();

        /// <summary>La salida del juego que representa este pasillo (null si es un túnel sin salida).</summary>
        public Exit? Exit { get; set; }

        public (int X, int Y) DoorTile => Tiles[Tiles.Count / 2];

        public bool IsVisibleTo(Player player)
        {
            if (!Rooms.Any(player.HasVisited))
                return false;
            return Rooms.Count < 2 || Exit is { IsEnabled: true };
        }
    }

    /// <summary>Divide el plano en pasillos y los relaciona con las salas y salidas del juego.</summary>
    internal sealed class Layout
    {
        public Layout(TileMap map, Dungeon dungeon)
        {
            Room? RoomAt(int x, int y) => dungeon.Rooms.FirstOrDefault(r => r.Area?.Contains(x, y) == true);

            var visited = new bool[map.Width, map.Height];
            for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
            {
                if (visited[x, y] || !map.IsWalkable(x, y) || RoomAt(x, y) is not null)
                    continue;

                // Relleno por inundación de un pasillo.
                var corridor = new Corridor();
                var queue = new Queue<(int X, int Y)>();
                queue.Enqueue((x, y));
                visited[x, y] = true;
                while (queue.Count > 0)
                {
                    (int cx, int cy) = queue.Dequeue();
                    corridor.Tiles.Add((cx, cy));
                    foreach ((int nx, int ny) in new[] { (cx + 1, cy), (cx - 1, cy), (cx, cy + 1), (cx, cy - 1) })
                    {
                        if (!map.IsWalkable(nx, ny) || visited[nx, ny]) continue;
                        Room? room = RoomAt(nx, ny);
                        if (room is not null) { corridor.Rooms.Add(room); continue; }
                        visited[nx, ny] = true;
                        queue.Enqueue((nx, ny));
                    }
                }

                if (corridor.Rooms.Count == 2)
                {
                    Room a = corridor.Rooms.First(), b = corridor.Rooms.Last();
                    corridor.Exit = a.AllExits.FirstOrDefault(e => e.Destination == b);
                }

                corridor.Tiles.Sort((p, q) => p.Y != q.Y ? p.Y.CompareTo(q.Y) : p.X.CompareTo(q.X));
                Corridors.Add(corridor);
            }
        }

        public List<Corridor> Corridors { get; } = new();
    }
}

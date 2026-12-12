using System.Text;

namespace AdventureGame;

/// <summary>
/// BONO — dibuja el plano del calabozo (TileMap). Cada cuadro ocupa 2 caracteres:
///
///   []  pared          (dos espacios) piso           ..  piso de una sala oscura sin iluminar
///   PL  tú             ::  puerta cerrada             <>  entrada/salida del calabozo
///   LA SW PO KE CH $$ LV GO go   objetos y criaturas (MapTile de cada clase)
///
/// Cada cosa se dibuja en su cuadro real (Position) y el jugador (PL) en el suyo.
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
        TileMap map = dungeon.TileMap;
        var canvas = new string?[map.Width, map.Height];
        List<Room> corridorsShown = dungeon.Corridors.Where(c => IsCorridorKnown(dungeon, c, player)).ToList();

        // 0) Solo para MAP: el plano completo. Las paredes y los pisos se ven aunque no se hayan explorado,
        //    pero un pasaje oculto se dibuja como pared hasta que la palanca lo abre.
        if (fullMap)
        {
            for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
                canvas[x, y] = map[x, y] == TileMap.Wall ? WallTile : FloorTile;

            foreach (Room corridor in dungeon.Corridors)
            foreach (Tile t in corridor.Tiles)
                canvas[t.X, t.Y] = corridor.IsHiddenPassage ? WallTile : map[t] == TileMap.Entrance ? ExitTile : FloorTile;
        }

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

        // 2) Pasillos conocidos, con sus paredes.
        foreach (Room corridor in corridorsShown)
        foreach (Tile t in corridor.Tiles)
        {
            canvas[t.X, t.Y] = map[t] == TileMap.Entrance ? ExitTile : FloorTile;
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (map.IsInside(t.X + dx, t.Y + dy) && map[t.X + dx, t.Y + dy] == TileMap.Wall)
                    canvas[t.X + dx, t.Y + dy] = WallTile;
        }

        // 3) Lo que hay en cada cuadro (solo en salas vistas con luz y pasillos conocidos), y el jugador encima.
        IEnumerable<Room> areasWithContents = dungeon.Rooms.Where(player.HasSeen).Concat(corridorsShown);
        foreach (Room area in areasWithContents)
        foreach (GameObject thing in area.Objects.Cast<GameObject>().Concat(area.Items).Concat(area.Creatures))
        {
            if (thing.Position is not { } p) continue;
            string? tile = thing switch
            {
                Door { IsOpen: false } => ClosedDoorTile,
                Door => null,
                Creature { IsVisible: false } => null,
                _ => thing.MapTile
            };
            if (tile is not null)
                canvas[p.X, p.Y] = tile;
        }

        canvas[player.Position.X, player.Position.Y] = PlayerTile;

        (int x0, int y0, int x1, int y1) = fullMap
            ? (0, 0, map.Width - 1, map.Height - 1)
            : Window(player.Position, map);
        return Compose(canvas, x0, y0, x1, y1, player);
    }

    /// <summary>
    /// Un pasillo se conoce si el jugador ya lo pisó, o si sale de una sala visitada y no está oculto.
    /// </summary>
    private static bool IsCorridorKnown(Dungeon dungeon, Room corridor, Player player)
    {
        if (player.HasVisited(corridor))
            return true;
        if (corridor.IsHiddenPassage)
            return false;
        return dungeon.RoomsTouching(corridor).Any(player.HasVisited);
    }

    /// <summary>Ventana de (2*ViewRadiusX+1) x (2*ViewRadiusY+1) cuadros centrada en el jugador.</summary>
    private static (int, int, int, int) Window(Tile center, TileMap map)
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
}

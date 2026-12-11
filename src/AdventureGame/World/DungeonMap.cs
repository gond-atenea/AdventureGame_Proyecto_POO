using System.Text;

namespace AdventureGame;

/// <summary>
/// BONO — comando MAP (y mapa automático después de cada movimiento).
/// Cada sala es una celda de dos líneas: nombre y contenido.
///
///   [*Great Hall ]---[ Crypt      ]      * = sala actual
///   [ S G        ]   [ (dark)     ]      ? = sala vecina conocida, sin explorar
///          #                             --- y |  = pasajes;  # = puerta cerrada
///
/// El contenido usa el MapSymbol de cada objeto/criatura (polimorfismo). Solo se muestra el
/// contenido de las salas que el jugador ha visto con luz: una sala oscura sin explorar con
/// lámpara aparece como "(dark)". El Grue nunca aparece y los pasajes ocultos solo aparecen
/// cuando la palanca los revela.
/// </summary>
public static class DungeonMap
{
    private const int InnerWidth = 12;
    private const int CellWidth = InnerWidth + 2;   // "[" + 12 + "]"
    private const int GapWidth = 3;                 // "---"

    public const string Legend =
        "Legend: * you   ? unexplored   # closed door   L lamp   S sword   P potion\n"
      + "        K key   C chest   $ treasure   V lever   G goblin   g defeated goblin";

    public static string Render(Dungeon dungeon, Player player)
    {
        HashSet<Room> known = KnownRooms(player);
        Dictionary<(int X, int Y), Room> grid = dungeon.Rooms.ToDictionary(r => (r.MapX, r.MapY));
        int maxX = dungeon.Rooms.Max(r => r.MapX);
        int maxY = dungeon.Rooms.Max(r => r.MapY);

        var lines = new List<string>();

        for (int y = 0; y <= maxY; y++)
        {
            var nameLine = new StringBuilder();
            var contentLine = new StringBuilder();
            var linkLine = new StringBuilder();

            for (int x = 0; x <= maxX; x++)
            {
                Room? room = grid.GetValueOrDefault((x, y));
                bool show = room is not null && known.Contains(room);

                nameLine.Append(show ? "[" + NameLabel(room!, player) + "]" : Blank(CellWidth));
                contentLine.Append(show ? "[" + ContentLabel(room!, player) + "]" : Blank(CellWidth));

                if (x < maxX)
                {
                    char? east = show ? LinkSymbol(room!, Direction.East, grid.GetValueOrDefault((x + 1, y)), player, known) : null;
                    nameLine.Append(east switch
                    {
                        '#' => "-#-",
                        char _ => "---",
                        null => Blank(GapWidth)
                    });
                    contentLine.Append(Blank(GapWidth));
                }

                char? south = show ? LinkSymbol(room!, Direction.South, grid.GetValueOrDefault((x, y + 1)), player, known) : null;
                linkLine.Append(Blank(CellWidth / 2)).Append(south ?? ' ').Append(Blank(CellWidth - CellWidth / 2 - 1));
                if (x < maxX)
                    linkLine.Append(Blank(GapWidth));
            }

            lines.Add(nameLine.ToString().TrimEnd());
            lines.Add(contentLine.ToString().TrimEnd());
            if (y < maxY)
                lines.Add(linkLine.ToString().TrimEnd());
        }

        // Quita filas vacías arriba y abajo (zonas del calabozo aún desconocidas).
        IEnumerable<string> drawn = lines
            .SkipWhile(string.IsNullOrWhiteSpace)
            .Reverse().SkipWhile(string.IsNullOrWhiteSpace).Reverse();

        var text = new StringBuilder();
        text.AppendLine(StatusLine(player));
        foreach (string line in drawn)
            text.AppendLine(line);
        text.Append(Legend);
        return text.ToString();
    }

    /// <summary>"Health: Healthy   Carrying: L S K"</summary>
    private static string StatusLine(Player player)
    {
        string carried = player.Inventory.IsEmpty
            ? "nothing"
            : string.Join(" ", player.Inventory.Items.Select(i => i.MapSymbol).Where(c => c is not null));
        return $"Health: {player.Condition}   Carrying: {carried}";
    }

    /// <summary>Salas visitadas + vecinas a las que se ve una salida desde una sala visitada.</summary>
    private static HashSet<Room> KnownRooms(Player player)
    {
        var known = new HashSet<Room>(player.VisitedRooms);
        foreach (Room visited in player.VisitedRooms)
        foreach (Exit exit in visited.VisibleExits)
            known.Add(exit.Destination);
        return known;
    }

    /// <summary>'|' o '-' para un pasaje conocido, '#' si lo cierra una puerta, null si no se dibuja.</summary>
    private static char? LinkSymbol(Room room, Direction direction, Room? neighbour, Player player,
        HashSet<Room> known)
    {
        if (neighbour is null || !known.Contains(neighbour))
            return null;
        if (!player.HasVisited(room) && !player.HasVisited(neighbour))
            return null;

        Exit? exit = room.GetExit(direction);
        if (exit?.Destination != neighbour)
            return null;

        if (exit.Door is { IsOpen: false })
            return '#';
        return direction is Direction.North or Direction.South ? '|' : '-';
    }

    private static string NameLabel(Room room, Player player)
    {
        if (!player.HasVisited(room))
            return Center("?");

        string prefix = room == player.CurrentRoom ? "*" : " ";
        return Fit(prefix + room.Name);
    }

    private static string ContentLabel(Room room, Player player)
    {
        if (!player.HasVisited(room))
            return Blank(InnerWidth);
        if (!player.HasSeen(room))
            return Fit(" (dark)");

        IEnumerable<GameObject> visible = room.Items.Cast<GameObject>()
            .Concat(room.Objects)
            .Concat(room.Creatures.Where(c => c.IsVisible));

        string symbols = string.Join(" ", visible
            .Select(o => o.MapSymbol)
            .Where(s => s is not null));

        return Fit(" " + symbols);
    }

    private static string Fit(string text) =>
        text.Length > InnerWidth ? text[..InnerWidth] : text.PadRight(InnerWidth);

    private static string Center(string text) =>
        text.PadLeft((InnerWidth + text.Length) / 2).PadRight(InnerWidth);

    private static string Blank(int width) => new(' ', width);
}

using System.Text;

namespace AdventureGame;

/// <summary>
/// BONO — comando MAP. Dibuja en texto la cuadrícula del calabozo:
///   [*Great Hall ]  sala actual
///   [ Library    ]  sala visitada
///   [     ?      ]  sala vecina conocida pero no visitada
///   ---  |          pasajes conocidos (salidas habilitadas desde salas visitadas)
/// Las salas que el jugador no conoce no se dibujan, y los pasajes ocultos solo aparecen
/// cuando la palanca los revela.
/// </summary>
public static class DungeonMap
{
    private const int CellWidth = 14;   // "[" + 12 caracteres + "]"
    private const int GapWidth = 3;     // "---"
    private const int InnerWidth = CellWidth - 2;

    public static string Render(Dungeon dungeon, Player player)
    {
        HashSet<Room> known = KnownRooms(player);
        Dictionary<(int X, int Y), Room> grid = dungeon.Rooms.ToDictionary(r => (r.MapX, r.MapY));
        int maxX = dungeon.Rooms.Max(r => r.MapX);
        int maxY = dungeon.Rooms.Max(r => r.MapY);

        var lines = new List<string>();

        for (int y = 0; y <= maxY; y++)
        {
            var roomLine = new StringBuilder();
            var linkLine = new StringBuilder();

            for (int x = 0; x <= maxX; x++)
            {
                grid.TryGetValue((x, y), out Room? room);
                bool show = room is not null && known.Contains(room);

                roomLine.Append(show ? Cell(room!, player) : new string(' ', CellWidth));

                // Conector horizontal hacia la derecha.
                if (x < maxX)
                {
                    grid.TryGetValue((x + 1, y), out Room? right);
                    roomLine.Append(show && IsKnownLink(room!, Direction.East, right, player, known)
                        ? new string('-', GapWidth)
                        : new string(' ', GapWidth));
                }

                // Conector vertical hacia abajo.
                grid.TryGetValue((x, y + 1), out Room? below);
                bool down = show && IsKnownLink(room!, Direction.South, below, player, known);
                linkLine.Append(new string(' ', CellWidth / 2))
                        .Append(down ? '|' : ' ')
                        .Append(new string(' ', CellWidth - CellWidth / 2 - 1));
                if (x < maxX)
                    linkLine.Append(new string(' ', GapWidth));
            }

            lines.Add(roomLine.ToString().TrimEnd());
            if (y < maxY)
                lines.Add(linkLine.ToString().TrimEnd());
        }

        // Quita filas vacías arriba y abajo (zonas del calabozo aún desconocidas).
        IEnumerable<string> drawn = lines
            .SkipWhile(string.IsNullOrWhiteSpace)
            .Reverse().SkipWhile(string.IsNullOrWhiteSpace).Reverse();

        var text = new StringBuilder();
        text.AppendLine("Dungeon map (* = you are here, ? = unexplored):");
        text.AppendLine();
        foreach (string line in drawn)
            text.AppendLine(line);
        return text.ToString().TrimEnd();
    }

    /// <summary>Salas visitadas + vecinas a las que se puede ver una salida desde una sala visitada.</summary>
    private static HashSet<Room> KnownRooms(Player player)
    {
        var known = new HashSet<Room>(player.VisitedRooms);
        foreach (Room visited in player.VisitedRooms)
        foreach (Exit exit in visited.VisibleExits)
            known.Add(exit.Destination);
        return known;
    }

    private static bool IsKnownLink(Room room, Direction direction, Room? neighbour, Player player,
        HashSet<Room> known)
    {
        if (neighbour is null || !known.Contains(neighbour))
            return false;
        if (!player.HasVisited(room) && !player.HasVisited(neighbour))
            return false;

        return room.GetExit(direction)?.Destination == neighbour;
    }

    private static string Cell(Room room, Player player)
    {
        string label;
        if (room == player.CurrentRoom)
            label = "*" + room.Name;
        else if (player.HasVisited(room))
            label = " " + room.Name;
        else
            label = "?";

        if (label.Length > InnerWidth)
            label = label[..InnerWidth];

        // Centra el "?"; alinea a la izquierda los nombres.
        label = label == "?"
            ? label.PadLeft((InnerWidth + 1) / 2).PadRight(InnerWidth)
            : label.PadRight(InnerWidth);

        return "[" + label + "]";
    }
}

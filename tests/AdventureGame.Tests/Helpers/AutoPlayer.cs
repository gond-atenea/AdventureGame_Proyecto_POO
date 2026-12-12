namespace AdventureGame.Tests.Helpers;

/// <summary>
/// Jugador automático para pruebas: recorre el calabozo base usando SOLO comandos de texto,
/// buscando el camino más corto (BFS) por salidas que se pueden cruzar.
/// Sirve para comprobar que cualquier colocación aleatoria de objetos se puede ganar.
/// </summary>
public sealed class AutoPlayer
{
    private readonly Game _game;

    public AutoPlayer(Game game) => _game = game;

    public List<string> Log { get; } = new();

    private Player Player => _game.Player;

    public ActionResult Do(string command)
    {
        ActionResult result = _game.ProcessCommand(command);
        Log.Add($"> {command}\n{result.Message}");
        return result;
    }

    public void Play()
    {
        Dungeon d = _game.Dungeon;

        CollectItem("lamp");
        Do("use lamp");
        CollectItem("sword");
        CollectItem("potion");
        CollectItem("iron key");

        GoTo(d.GetRoom(DungeonFactory.RoomNames.GreatHall)!);
        Do("open iron door");

        CollectItem("golden key");

        GoTo(d.GetRoom(DungeonFactory.RoomNames.Library)!);
        Do("interact lever");

        GoTo(d.GetRoom(DungeonFactory.RoomNames.Treasury)!);
        Do("open chest");
        Do("take treasure");
    }

    private void CollectItem(string name)
    {
        Room? room = _game.Dungeon.Rooms.FirstOrDefault(r => r.FindItem(name) is not null);
        if (room is null)
            return; // Ya está en el inventario.

        GoTo(room);
        Do($"take {name}");
    }

    private void GoTo(Room target)
    {
        List<Direction> path = FindPath(Player.CurrentRoom, target)
            ?? throw new InvalidOperationException($"No path from {Player.CurrentRoom} to {target}.");

        foreach (Direction direction in path)
        {
            // Si un goblin activo protege la salida, primero se usa la espada.
            Exit exit = Player.CurrentRoom.GetExit(direction)!;
            if (Player.CurrentRoom.Creatures.OfType<Goblin>().Any(g => g.IsActive && g.GuardedExit == exit))
                Do("use sword");

            Do($"go {direction.ToText()}");
            if (Player.CurrentRoom != exit.Destination)
                throw new InvalidOperationException($"Move {direction} failed:\n{string.Join("\n", Log.TakeLast(3))}");
        }
    }

    private static List<Direction>? FindPath(Room from, Room to)
    {
        var previous = new Dictionary<Room, (Room Room, Direction Direction)>();
        var queue = new Queue<Room>();
        var seen = new HashSet<Room> { from };
        queue.Enqueue(from);

        while (queue.Count > 0)
        {
            Room room = queue.Dequeue();
            if (room == to)
                break;

            foreach (Exit exit in room.VisibleExits.Where(e => e.CanTraverse()))
            {
                if (seen.Add(exit.Destination))
                {
                    previous[exit.Destination] = (room, exit.Direction);
                    queue.Enqueue(exit.Destination);
                }
            }
        }

        if (!seen.Contains(to))
            return null;

        var path = new List<Direction>();
        for (Room current = to; current != from; current = previous[current].Room)
            path.Insert(0, previous[current].Direction);
        return path;
    }
}

namespace AdventureGame.Tests.Helpers;

/// <summary>
/// Jugador automático para pruebas: recorre el calabozo base usando SOLO comandos de texto.
/// Para cambiar de sala usa GO (por las salidas); dentro de una sala camina con W/A/S/D ("d 5", "w 3"...).
/// Sirve para comprobar que cualquier colocación aleatoria de objetos se puede ganar.
/// </summary>
public sealed class AutoPlayer
{
    private readonly Game _game;

    public AutoPlayer(Game game) => _game = game;

    /// <summary>Cada comando con su respuesta.</summary>
    public List<string> Log { get; } = new();

    /// <summary>Solo los comandos, en orden.</summary>
    public List<string> Commands { get; } = new();

    private Player Player => _game.Player;
    private Dungeon Dungeon => _game.Dungeon;

    public ActionResult Do(string command)
    {
        ActionResult result = _game.ProcessCommand(command);
        Commands.Add(command);
        Log.Add($"> {command}\n{result.Message}");
        return result;
    }

    public void Play()
    {
        TakeItem("lamp");
        Do("use lamp");
        TakeItem("sword");
        TakeItem("potion");

        DefeatGoblin(DungeonFactory.CryptGoblinTile); // Por si alguna llave está en la Cripta.
        TakeItem("iron key");

        GoNextTo(Find("iron door").Position!.Value);
        Do("open door");

        TakeItem("golden key");
        DefeatGoblin(DungeonFactory.TreasuryGoblinTile);

        GoNextTo(Find("lever").Position!.Value);
        Do("interact lever");

        GoNextTo(Find("chest").Position!.Value);
        Do("open chest");
        Do("take treasure");
    }

    public void TakeItem(string name)
    {
        if (Player.Inventory.FindByName(name) is not null)
            return;
        GoNextTo(Find(name).Position!.Value);
        Do($"take {name}");
    }

    public void DefeatGoblin(Tile goblinTile)
    {
        GoNextTo(goblinTile);
        Do("use sword");
    }

    public GameObject Find(string name) =>
        Dungeon.Things().Select(t => t.Thing).First(t => t.Matches(name) && t.Position is not null);

    /// <summary>Letra W/A/S/D de cada dirección.</summary>
    public static string Key(Direction direction) => direction switch
    {
        Direction.North => "w",
        Direction.West => "a",
        Direction.South => "s",
        _ => "d"
    };

    /// <summary>
    /// Llega hasta quedar al lado (en cruz) del cuadro <paramref name="target"/>: primero con GO hasta la sala
    /// del objetivo (o una sala junto a su pasillo) y después caminando con W/A/S/D.
    /// </summary>
    public void GoNextTo(Tile target)
    {
        Room? targetArea = Dungeon.RoomAt(target);
        if (targetArea is not null && !Player.Position.IsNextTo(target))
        {
            IEnumerable<Room> goals = targetArea.IsCorridor ? Dungeon.RoomsTouching(targetArea) : new[] { targetArea };
            if (!goals.Contains(Player.CurrentRoom) && Player.CurrentRoom != targetArea)
                GoToRoom(goals.ToList());
        }

        WalkNextTo(target);
    }

    /// <summary>Camina con W/A/S/D hasta quedar al lado del cuadro.</summary>
    public void WalkNextTo(Tile target)
    {
        for (int guard = 0; guard < 200 && !Player.Position.IsNextTo(target); guard++)
        {
            List<Direction> path = FindPath(Player.Position, target)
                ?? throw new InvalidOperationException($"No path from {Player.Position} to {target}.\n{string.Join("\n", Log.TakeLast(3))}");

            Direction direction = path[0];
            int steps = Math.Min(path.TakeWhile(d => d == direction).Count(), CommandParser.MaxSteps);
            Tile before = Player.Position;

            Do(steps == 1 ? Key(direction) : $"{Key(direction)} {steps}");

            if (Player.Position == before || !Player.IsAlive)
                throw new InvalidOperationException($"Could not move:\n{string.Join("\n", Log.TakeLast(3))}");
        }
    }

    /// <summary>Usa GO, sala por sala, hasta llegar a una de las salas <paramref name="goals"/>.</summary>
    public void GoToRoom(List<Room> goals)
    {
        var previous = new Dictionary<Room, (Room From, Direction Direction)>();
        var queue = new Queue<Room>();
        queue.Enqueue(Player.CurrentRoom);
        var seen = new HashSet<Room> { Player.CurrentRoom };
        Room? reached = null;

        while (queue.Count > 0)
        {
            Room room = queue.Dequeue();
            if (goals.Contains(room)) { reached = room; break; }
            foreach ((Direction direction, Room next) in Neighbours(room))
            {
                if (seen.Add(next))
                {
                    previous[next] = (room, direction);
                    queue.Enqueue(next);
                }
            }
        }

        if (reached is null)
            throw new InvalidOperationException($"No route from {Player.CurrentRoom} to {string.Join(", ", goals)}.");

        var route = new List<Direction>();
        for (Room current = reached; current != Player.CurrentRoom; current = previous[current].From)
            route.Insert(0, previous[current].Direction);

        foreach (Direction direction in route)
            Do($"go {direction.ToText()}");
    }

    /// <summary>Salas a las que se puede pasar con GO (salida habilitada, puerta abierta, sin goblin activo).</summary>
    private IEnumerable<(Direction, Room)> Neighbours(Room area)
    {
        List<Room> sources = area.IsCorridor ? Dungeon.RoomsTouching(area).ToList() : new List<Room> { area };
        HashSet<Exit> guarded = Dungeon.Things().Select(t => t.Thing).OfType<Goblin>()
            .Where(g => g.IsActive).Select(g => g.GuardedExit).ToHashSet();

        foreach (Room source in sources)
        foreach (Exit exit in source.VisibleExits)
        {
            if (!exit.CanTraverse() || guarded.Contains(exit)) continue;
            if (area.IsCorridor && !sources.Contains(exit.Destination)) continue;
            yield return (exit.Direction, exit.Destination);
        }
    }

    // Datos que se calculan una vez por búsqueda de camino (revisar todo el calabozo por cada cuadro es lento).
    private HashSet<Tile> _creatureTiles = new();
    private readonly Dictionary<Tile, bool> _passable = new();
    private readonly Dictionary<Tile, Room?> _areas = new();

    private bool IsPassable(Tile tile)
    {
        if (!_passable.TryGetValue(tile, out bool ok))
            _passable[tile] = ok = Dungeon.BlockerAt(tile) is null;
        return ok && !_creatureTiles.Contains(tile);
    }

    private Room? AreaAt(Tile tile)
    {
        if (!_areas.TryGetValue(tile, out Room? area))
            _areas[tile] = area = Dungeon.RoomAt(tile);
        return area;
    }

    /// <summary>
    /// Camino que necesita MENOS COMANDOS (no necesariamente menos cuadros): cada giro, y cada paso que
    /// sigue a la entrada en otra sala o pasillo (el movimiento se detiene ahí), cuesta un comando nuevo.
    /// </summary>
    private List<Direction>? FindPath(Tile from, Tile target)
    {
        _passable.Clear(); // Las puertas y pasajes pueden haber cambiado desde la última búsqueda.
        _creatureTiles = Dungeon.Things()
            .Where(t => t.Thing is Creature { IsActive: true, IsVisible: true })
            .Select(t => t.Thing.Position!.Value)
            .ToHashSet();

        var best = new Dictionary<(Tile, Direction?), (int Commands, int Steps)>();
        var previous = new Dictionary<(Tile, Direction?), (Tile, Direction?)>();
        var queue = new PriorityQueue<(Tile Tile, Direction? Dir), (int, int)>();
        (Tile, Direction?) start = (from, null);
        best[start] = (0, 0);
        queue.Enqueue(start, (0, 0));
        (Tile, Direction?)? goal = null;

        while (queue.TryDequeue(out (Tile Tile, Direction? Dir) state, out (int Commands, int Steps) cost))
        {
            if (best[state] != cost) continue;
            if (state.Tile.IsNextTo(target)) { goal = state; break; }

            Room? here = AreaAt(state.Tile);
            Room? before = state.Dir is { } d0 ? AreaAt(state.Tile.Step(d0.Opposite())) : here;
            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                Tile next = state.Tile.Step(direction);
                if (!IsPassable(next)) continue;
                bool newCommand = state.Dir != direction || here != before;
                (int, int) nextCost = (cost.Commands + (newCommand ? 1 : 0), cost.Steps + 1);
                (Tile, Direction?) nextState = (next, direction);
                if (!best.TryGetValue(nextState, out (int, int) known) || nextCost.CompareTo(known) < 0)
                {
                    best[nextState] = nextCost;
                    previous[nextState] = state;
                    queue.Enqueue(nextState, nextCost);
                }
            }
        }

        if (goal is null)
            return null;

        var path = new List<Direction>();
        for ((Tile, Direction?) current = goal.Value; current.Item1 != from || current.Item2 is not null; current = previous[current])
        {
            if (current.Item2 is not { } dir) break;
            path.Insert(0, dir);
        }
        return path;
    }
}

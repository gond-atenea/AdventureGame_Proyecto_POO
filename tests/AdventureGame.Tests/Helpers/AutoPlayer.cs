namespace AdventureGame.Tests.Helpers;

/// <summary>
/// Jugador automático para pruebas: recorre el calabozo base usando SOLO comandos de texto.
/// Busca el camino más corto cuadro por cuadro (BFS) y lo escribe como "north 5", "west 3"...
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

    /// <summary>Camina hasta quedar al lado (en cruz) del cuadro <paramref name="target"/>.</summary>
    public void GoNextTo(Tile target)
    {
        for (int guard = 0; guard < 200 && !Player.Position.IsNextTo(target); guard++)
        {
            List<Direction> path = FindPath(Player.Position, target)
                ?? throw new InvalidOperationException($"No path from {Player.Position} to {target}.\n{string.Join("\n", Log.TakeLast(3))}");

            Direction direction = path[0];
            int steps = Math.Min(path.TakeWhile(d => d == direction).Count(), CommandParser.MaxSteps);
            Tile before = Player.Position;

            Do(steps == 1 ? direction.ToText() : $"{direction.ToText()} {steps}");

            if (Player.Position == before || !Player.IsAlive)
                throw new InvalidOperationException($"Could not move:\n{string.Join("\n", Log.TakeLast(3))}");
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

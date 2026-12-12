namespace AdventureGame;

/// <summary>
/// El calabozo: el plano de cuadros (TileMap), las salas con nombre, los pasillos que las unen,
/// el cuadro inicial y el tesoro. Sabe qué hay en cada cuadro y qué cuadros se pueden pisar.
/// </summary>
public sealed class Dungeon
{
    private readonly List<Room> _rooms = new();
    private readonly List<Room> _corridors = new();

    public Dungeon(TileMap map, Room startRoom, Tile startTile, Treasure treasure, int seed = 0)
    {
        TileMap = map;
        StartRoom = startRoom;
        StartTile = startTile;
        Treasure = treasure;
        Seed = seed;
        AddRoom(startRoom);
    }

    public TileMap TileMap { get; }

    public Room StartRoom { get; }

    public Tile StartTile { get; }

    public Treasure Treasure { get; }

    /// <summary>Semilla usada para colocar los objetos al azar (0 si el calabozo se armó a mano).</summary>
    public int Seed { get; }

    /// <summary>Salas con nombre.</summary>
    public IReadOnlyList<Room> Rooms => _rooms;

    /// <summary>Pasillos creados a partir del plano (ver BuildCorridors).</summary>
    public IReadOnlyList<Room> Corridors => _corridors;

    /// <summary>Salas y pasillos.</summary>
    public IEnumerable<Room> AllAreas => _rooms.Concat(_corridors);

    public void AddRoom(Room room)
    {
        if (!_rooms.Contains(room))
            _rooms.Add(room);
    }

    public Room? GetRoom(string name) =>
        _rooms.FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>La sala o el pasillo que contiene el cuadro (null si es pared o está fuera del plano).</summary>
    public Room? RoomAt(Tile tile) =>
        _rooms.FirstOrDefault(r => r.ContainsTile(tile)) ?? _corridors.FirstOrDefault(c => c.ContainsTile(tile));

    /// <summary>
    /// Recorre el plano y crea un pasillo por cada grupo de cuadros de piso que no pertenece a ninguna sala.
    /// Un pasillo que toca dos salas representa la salida del juego entre ellas; si esa salida tiene puerta,
    /// la puerta se coloca en el cuadro central del pasillo. Se llama una vez, después de conectar las salas.
    /// </summary>
    public void BuildCorridors()
    {
        _corridors.Clear();
        var assigned = new HashSet<Tile>();

        for (int y = 0; y < TileMap.Height; y++)
        for (int x = 0; x < TileMap.Width; x++)
        {
            var start = new Tile(x, y);
            if (!TileMap.IsWalkable(start) || assigned.Contains(start) || _rooms.Any(r => r.ContainsTile(start)))
                continue;

            var tiles = new List<Tile>();
            var touching = new HashSet<Room>();
            var queue = new Queue<Tile>();
            queue.Enqueue(start);
            assigned.Add(start);

            while (queue.Count > 0)
            {
                Tile tile = queue.Dequeue();
                tiles.Add(tile);
                foreach (Direction direction in Enum.GetValues<Direction>())
                {
                    Tile next = tile.Step(direction);
                    if (!TileMap.IsWalkable(next) || assigned.Contains(next)) continue;
                    Room? room = _rooms.FirstOrDefault(r => r.ContainsTile(next));
                    if (room is not null) { touching.Add(room); continue; }
                    assigned.Add(next);
                    queue.Enqueue(next);
                }
            }

            Exit? exit = null;
            if (touching.Count == 2)
            {
                Room a = touching.First(), b = touching.Last();
                exit = a.AllExits.FirstOrDefault(e => e.Destination == b);
            }

            tiles.Sort((p, q) => p.Y != q.Y ? p.Y.CompareTo(q.Y) : p.X.CompareTo(q.X));
            Room corridor = Room.CreateCorridor(tiles, exit);
            if (exit?.Door is { } door)
                corridor.AddObject(door, tiles[tiles.Count / 2]);

            _corridors.Add(corridor);
        }
    }

    /// <summary>Salas que toca un pasillo (para el mapa y las pruebas).</summary>
    internal IEnumerable<Room> RoomsTouching(Room corridor) =>
        _rooms.Where(room => corridor.Tiles.Any(t =>
            Enum.GetValues<Direction>().Any(d => room.ContainsTile(t.Step(d)))));

    /// <summary>El pasillo que une dos salas (null si están pegadas, sin pasillo).</summary>
    public Room? CorridorBetween(Room a, Room b) =>
        _corridors.FirstOrDefault(c => RoomsTouching(c).Contains(a) && RoomsTouching(c).Contains(b));

    /// <summary>
    /// Cuadro donde aparece el jugador al pasar con GO de <paramref name="from"/> a <paramref name="to"/>:
    /// el cuadro de piso de la sala destino que está junto al pasillo que las une.
    /// </summary>
    public Tile ArrivalTile(Room from, Room to)
    {
        IEnumerable<Tile> doorway = (CorridorBetween(from, to) ?? from).Tiles;
        foreach (Tile tile in doorway)
        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            Tile inside = tile.Step(direction);
            if (to.ContainsTile(inside) && TileMap.IsWalkable(inside))
                return inside;
        }

        return to.Tiles.First(t => TileMap.IsWalkable(t));
    }

    /// <summary>Todo lo que hay en el suelo del calabozo, con la sala o pasillo donde está.</summary>
    public IEnumerable<(Room Room, GameObject Thing)> Things() =>
        AllAreas.SelectMany(area =>
            area.Items.Cast<GameObject>().Concat(area.Objects).Concat(area.Creatures)
                .Select(thing => (area, thing)));

    /// <summary>Objetos, objetos fijos y criaturas visibles al lado (en cruz) de un cuadro, o en el mismo cuadro.</summary>
    public IEnumerable<GameObject> ThingsNear(Tile tile) =>
        Things().Select(t => t.Thing)
            .Where(thing => thing.Position is { } p && p.IsNextTo(tile))
            .Where(thing => thing is not Creature creature || creature.IsVisible)
            .Distinct();

    /// <summary>La sala o pasillo donde está un objeto (null si no está en el suelo).</summary>
    public Room? AreaOf(GameObject thing) => Things().FirstOrDefault(t => t.Thing == thing).Room;

    /// <summary>
    /// ¿Por qué no se puede pisar un cuadro? null = se puede pisar.
    /// Las criaturas no se revisan aquí: Game les pregunta cómo reaccionan (el goblin hiere o derrota).
    /// </summary>
    public string? BlockerAt(Tile tile)
    {
        Room? area = TileMap.IsWalkable(tile) ? RoomAt(tile) : null;
        if (area is null || area.IsHiddenPassage)
            return "a wall";

        // Solo una puerta cerrada bloquea; el cofre y la palanca se pueden pisar.
        Door? closedDoor = AllAreas.SelectMany(a => a.Objects).OfType<Door>()
            .FirstOrDefault(d => d.Position == tile && !d.IsOpen);
        return closedDoor is null ? null : $"the {closedDoor.Name} (closed)";
    }

    /// <summary>
    /// Conecta dos salas en ambos sentidos (a -> b en <paramref name="direction"/>, b -> a en la opuesta).
    /// Ambas salidas comparten la misma puerta, si la hay (BuildCorridors la coloca en su pasillo).
    /// </summary>
    public static (Exit Forward, Exit Back) ConnectRooms(Room a, Direction direction, Room b,
        Door? door = null, bool hidden = false)
    {
        var forward = new Exit(direction, b, door, isEnabled: !hidden);
        var back = new Exit(direction.Opposite(), a, door, isEnabled: !hidden);
        a.AddExit(forward);
        b.AddExit(back);
        return (forward, back);
    }

    /// <summary>Crea el calabozo del juego. Misma semilla = misma colocación de objetos.</summary>
    public static Dungeon CreateBaseDungeon(int seed) => DungeonFactory.Create(seed);
}

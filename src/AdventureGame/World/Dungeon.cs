namespace AdventureGame;

/// <summary>Mantiene las habitaciones, la sala inicial y el tesoro.</summary>
public sealed class Dungeon
{
    private readonly List<Room> _rooms = new();

    public Dungeon(Room startRoom, Treasure treasure, int seed = 0)
    {
        StartRoom = startRoom;
        Treasure = treasure;
        Seed = seed;
        AddRoom(startRoom);
    }

    public Room StartRoom { get; }

    public Treasure Treasure { get; }

    /// <summary>Semilla usada para colocar los objetos al azar (0 si el calabozo se armó a mano).</summary>
    public int Seed { get; }

    public IReadOnlyList<Room> Rooms => _rooms;

    /// <summary>Plano de paredes y pisos para dibujar el mapa. null = se usa el mapa simple de cuadrícula.</summary>
    public TileMap? TileMap { get; init; }

    public void AddRoom(Room room)
    {
        if (!_rooms.Contains(room))
            _rooms.Add(room);
    }

    public Room? GetRoom(string name) =>
        _rooms.FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Conecta dos salas en ambos sentidos (a -> b en <paramref name="direction"/>, b -> a en la opuesta).
    /// Ambas salidas comparten la misma puerta, si la hay.
    /// </summary>
    public static (Exit Forward, Exit Back) ConnectRooms(Room a, Direction direction, Room b,
        Door? door = null, bool hidden = false)
    {
        var forward = new Exit(direction, b, door, isEnabled: !hidden);
        var back = new Exit(direction.Opposite(), a, door, isEnabled: !hidden);
        a.AddExit(forward);
        b.AddExit(back);

        if (door is not null)
        {
            a.AddObject(door);
            b.AddObject(door);
        }

        return (forward, back);
    }

    /// <summary>Crea el calabozo del juego. Misma semilla = misma colocación de objetos.</summary>
    public static Dungeon CreateBaseDungeon(int seed) => DungeonFactory.Create(seed);
}

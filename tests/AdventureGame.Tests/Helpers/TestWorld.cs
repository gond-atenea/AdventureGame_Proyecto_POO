namespace AdventureGame.Tests.Helpers;

/// <summary>
/// Un calabozo pequeño armado a mano. Cada sala ocupa 1 cuadro, así que un paso basta para cambiar de sala:
///
///        x: 0 1 2 3 4 5 6
///     y=0   # # # # # # #
///     y=1   # # D # # # #      D = Dark Room (oscura, con Grue)
///     y=2   # Q H S - X #      Q = Quiet Dark (oscura, sin Grue)  H = Hall (inicio)  S = Side Room (palanca)
///     y=3   # # + # # # #      - = pasaje secreto (se abre con la palanca)  X = Secret Room
///     y=4   # # V # # # #      + = pasillo con la puerta de madera (sin llave)  V = Vault
///     y=5   # # # # # # #
///
/// Lo que se agrega a una sala sin indicar cuadro queda en su único cuadro.
/// </summary>
public sealed class TestWorld
{
    public const string Plan =
        "1,1,1,1,1,1,1\n" +
        "1,1,0,1,1,1,1\n" +
        "1,0,0,0,0,0,1\n" +
        "1,1,0,1,1,1,1\n" +
        "1,1,0,1,1,1,1\n" +
        "1,1,1,1,1,1,1\n";

    public TestWorld()
    {
        Hall = Room1x1("Hall", 2, 2, dark: false);
        SideRoom = Room1x1("Side Room", 3, 2, dark: false);
        DarkRoom = Room1x1("Dark Room", 2, 1, dark: true);
        QuietDark = Room1x1("Quiet Dark", 1, 2, dark: true);
        SecretRoom = Room1x1("Secret Room", 5, 2, dark: false);
        Vault = Room1x1("Vault", 2, 4, dark: false);

        Treasure = new Treasure();
        Dungeon = new Dungeon(TileMap.Parse(Plan), Hall, new Tile(2, 2), Treasure);
        foreach (Room room in new[] { SideRoom, DarkRoom, QuietDark, SecretRoom, Vault })
            Dungeon.AddRoom(room);

        Dungeon.ConnectRooms(Hall, Direction.East, SideRoom);
        Dungeon.ConnectRooms(Hall, Direction.North, DarkRoom);
        Dungeon.ConnectRooms(Hall, Direction.West, QuietDark);
        WoodenDoor = new Door("wooden door", "Una puerta de madera.", "wood", startsLocked: false, "door");
        Dungeon.ConnectRooms(Hall, Direction.South, Vault, WoodenDoor);
        (Exit toSecret, Exit fromSecret) = Dungeon.ConnectRooms(SideRoom, Direction.East, SecretRoom, hidden: true);

        Dungeon.BuildCorridors();

        Lever = new Lever(toSecret, fromSecret);
        SideRoom.AddObject(Lever);
        DarkRoom.AddCreature(new Grue());

        Game = new Game(Dungeon);
    }

    public Room Hall { get; }
    public Room SideRoom { get; }
    public Room DarkRoom { get; }
    public Room QuietDark { get; }
    public Room SecretRoom { get; }
    public Room Vault { get; }
    public Door WoodenDoor { get; }
    public Lever Lever { get; }
    public Treasure Treasure { get; }
    public Dungeon Dungeon { get; }
    public Game Game { get; }
    public Player Player => Game.Player;

    public ActionResult Do(string command) => Game.ProcessCommand(command);

    /// <summary>Ejecuta varios comandos y devuelve el último resultado.</summary>
    public ActionResult DoAll(params string[] commands)
    {
        ActionResult last = ActionResult.Ok(string.Empty);
        foreach (string command in commands)
            last = Do(command);
        return last;
    }

    /// <summary>Pone una lámpara en el Hall (opcionalmente ya en el inventario y encendida).</summary>
    public Lamp AddLamp(bool carried = false, bool lit = false)
    {
        var lamp = new Lamp();
        if (carried) Player.Inventory.Add(lamp);
        else Hall.AddItem(lamp);
        if (lit) lamp.Use(Player);
        return lamp;
    }

    /// <summary>Un goblin parado en la Side Room: protege la salida al este del Hall.</summary>
    public Goblin AddGoblinInSideRoom()
    {
        var goblin = new Goblin(Hall.GetExit(Direction.East)!);
        SideRoom.AddCreature(goblin, new Tile(3, 2));
        return goblin;
    }

    private static Room Room1x1(string name, int x, int y, bool dark) =>
        new(name, $"The {name}.", dark) { Area = new TileRect(x, y, x, y) };
}

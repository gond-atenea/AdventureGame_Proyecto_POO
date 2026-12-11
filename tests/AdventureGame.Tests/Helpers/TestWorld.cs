namespace AdventureGame.Tests.Helpers;

/// <summary>
/// Calabozos pequeños armados a mano para que cada prueba controle exactamente qué hay en cada sala.
///
///   [Dark Room]*  (Grue)
///        |
///     [Hall] ---- [Side Room]
///
/// </summary>
public sealed class TestWorld
{
    public TestWorld()
    {
        Hall = new Room("Hall", "A plain lit hall.", isDark: false, mapX: 0, mapY: 1);
        SideRoom = new Room("Side Room", "A small lit room.", isDark: false, mapX: 1, mapY: 1);
        DarkRoom = new Room("Dark Room", "A room with no light of its own.", isDark: true, mapX: 0, mapY: 0);

        Treasure = new Treasure();
        Dungeon = new Dungeon(Hall, Treasure);
        Dungeon.AddRoom(SideRoom);
        Dungeon.AddRoom(DarkRoom);

        Dungeon.ConnectRooms(Hall, Direction.East, SideRoom);
        Dungeon.ConnectRooms(Hall, Direction.North, DarkRoom);
        DarkRoom.AddCreature(new Grue());

        Game = new Game(Dungeon);
    }

    public Room Hall { get; }
    public Room SideRoom { get; }
    public Room DarkRoom { get; }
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
}

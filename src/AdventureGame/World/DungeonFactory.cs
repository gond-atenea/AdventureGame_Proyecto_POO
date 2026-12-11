namespace AdventureGame;

/// <summary>
/// Construye el calabozo base. Las salas y sus conexiones son fijas y coinciden con el plano
/// Data/dungeon-map.txt (0 = piso, 1 = pared, 2 = entrada);
/// los objetos recogibles se colocan AL AZAR, pero siempre en salas donde el juego sigue
/// siendo ganable. La lámpara SIEMPRE cae en una sala iluminada.
///
///  Mapa (x, y):
///
///                    [Treasury]*          * = sala oscura
///                         | (pasaje oculto, palanca)
///    [Catacombs]*     [Library]
///         |               | (puerta de hierro, llave de hierro)
///    [Well Room] --- [Great Hall] --- [Crypt]*
///                         |      (goblin)
///                    [Entrance] --- [Armory]
/// </summary>
public static class DungeonFactory
{
    public const string IronKeyId = "iron";
    public const string GoldenKeyId = "golden";

    public static Dungeon Create(int seed)
    {
        var random = new Random(seed);

        // ---- Salas ----
        // Cada sala ocupa una zona del plano Data/dungeon-map.txt (x0, y0, x1, y1).
        var entrance = new Room("Entrance", "A cold stone hall at the mouth of the dungeon. Torches flicker on the walls.", false, 1, 3) { Area = new TileRect(29, 38, 42, 44) };
        var armory = new Room("Armory", "Racks of broken weapons and rotten shields line the walls.", false, 2, 3) { Area = new TileRect(53, 38, 66, 44) };
        var greatHall = new Room("Great Hall", "A vast hall with a high vaulted ceiling and stone pillars. Your footsteps echo.", false, 1, 2) { Area = new TileRect(26, 25, 45, 34) };
        var wellRoom = new Room("Well Room", "An old stone well sits in the middle of the room. Light falls from a crack above.", false, 0, 2) { Area = new TileRect(4, 26, 17, 33) };
        var catacombs = new Room("Catacombs", "A maze of narrow tunnels lined with ancient bones.", true, 0, 1) { Area = new TileRect(1, 13, 21, 23) };
        var crypt = new Room("Crypt", "Stone coffins stand in rows. The air smells of dust and decay.", true, 2, 2) { Area = new TileRect(52, 26, 67, 33) };
        var library = new Room("Library", "Dusty shelves full of crumbling books. Candles burn on a reading table.", false, 1, 1) { Area = new TileRect(27, 14, 44, 21) };
        var treasury = new Room("Treasury", "A small vault carved into the rock.", true, 1, 0) { Area = new TileRect(30, 2, 41, 8) };

        var treasure = new Treasure();
        var dungeon = new Dungeon(entrance, treasure, seed) { TileMap = TileMap.LoadDefault() };
        foreach (Room room in new[] { armory, greatHall, wellRoom, catacombs, crypt, library, treasury })
            dungeon.AddRoom(room);

        // ---- Conexiones ----
        Dungeon.ConnectRooms(entrance, Direction.East, armory);
        Dungeon.ConnectRooms(entrance, Direction.North, greatHall);
        Dungeon.ConnectRooms(greatHall, Direction.West, wellRoom);
        Dungeon.ConnectRooms(wellRoom, Direction.North, catacombs);
        (Exit toCrypt, _) = Dungeon.ConnectRooms(greatHall, Direction.East, crypt);

        var ironDoor = new Door("iron door", "A heavy door of black iron.", IronKeyId, startsLocked: true, "door");
        Dungeon.ConnectRooms(greatHall, Direction.North, library, ironDoor);

        (Exit toTreasury, Exit fromTreasury) =
            Dungeon.ConnectRooms(library, Direction.North, treasury, hidden: true);

        // ---- Objetos fijos y criaturas ----
        library.AddObject(new Lever(toTreasury, fromTreasury));
        treasury.AddObject(new TreasureChest(treasure, GoldenKeyId));
        greatHall.AddCreature(new Goblin(toCrypt));

        foreach (Room darkRoom in dungeon.Rooms.Where(r => r.IsDark))
            darkRoom.AddCreature(new Grue());

        // ---- Objetos recogibles al azar ----
        // Zona libre: salas a las que se llega sin pasar al goblin ni la puerta.
        Room[] freeLit = { entrance, armory, greatHall, wellRoom };
        Room[] freeAll = { entrance, armory, greatHall, wellRoom, catacombs };

        Pick(random, freeLit).AddItem(new Lamp());                     // Siempre en sala iluminada.
        Pick(random, freeAll).AddItem(new Weapon());                    // Antes del goblin.
        Pick(random, freeAll).AddItem(new Potion());                    // Antes del goblin.
        Pick(random, freeAll.Append(crypt).ToArray())                   // Antes de la puerta.
            .AddItem(new Key("iron key", "A heavy black iron key.", IronKeyId, "key"));
        Pick(random, freeAll.Append(crypt).Append(library).ToArray())   // Antes del cofre.
            .AddItem(new Key("golden key", "A small ornate golden key.", GoldenKeyId, "gold key", "key"));

        return dungeon;
    }

    private static Room Pick(Random random, IReadOnlyList<Room> rooms) => rooms[random.Next(rooms.Count)];
}

namespace AdventureGame;

/// <summary>
/// Construye el calabozo base. Las salas y sus conexiones son fijas y coinciden con el plano
/// Data/dungeon-map.txt (0 = piso, 1 = pared, 2 = entrada);
/// los objetos recogibles se colocan AL AZAR, pero siempre en salas donde el juego sigue
/// siendo ganable. La lámpara SIEMPRE cae en una sala iluminada.
///
///  Salas y conexiones:
///
///                         [Cámara del Tesoro]*        * = sala oscura (hay un Grue)
///                                 |  pasaje oculto (palanca de la Biblioteca)
///    [Catacumbas]*           [Biblioteca]
///         |                       |  puerta de hierro (llave de hierro)
///    [Sala del Pozo] ------ [Gran Salón] ------ [Cripta]*
///                                 |        (goblin)
///                            [Entrada] -------- [Armería]
/// </summary>
public static class DungeonFactory
{
    /// <summary>Nombres (en español) de las salas del calabozo base.</summary>
    public static class RoomNames
    {
        public const string Entrance = "Entrada";
        public const string Armory = "Armería";
        public const string GreatHall = "Gran Salón";
        public const string WellRoom = "Sala del Pozo";
        public const string Catacombs = "Catacumbas";
        public const string Crypt = "Cripta";
        public const string Library = "Biblioteca";
        public const string Treasury = "Cámara del Tesoro";
    }

    public const string IronKeyId = "iron";
    public const string GoldenKeyId = "golden";

    public static Dungeon Create(int seed)
    {
        var random = new Random(seed);

        // ---- Salas ----
        // Cada sala ocupa una zona del plano Data/dungeon-map.txt (x0, y0, x1, y1).
        var entrance = new Room(RoomNames.Entrance,
            "Un vestíbulo de piedra fría en la boca de la mazmorra. Las antorchas tiemblan en los muros y, "
            + "tras de ti, la reja por la que entraste se ha cerrado.", false) { Area = new TileRect(29, 38, 42, 44) };
        var armory = new Room(RoomNames.Armory,
            "Estantes de armas rotas y escudos podridos cubren las paredes. Aquí se armaban los guardias del rey.",
            false) { Area = new TileRect(53, 38, 66, 44) };
        var greatHall = new Room(RoomNames.GreatHall,
            "Un salón enorme con bóveda alta y columnas de piedra. Tus pasos retumban y, en lo alto, "
            + "cuelgan estandartes desteñidos de Valdoria.", false) { Area = new TileRect(26, 25, 45, 34) };
        var wellRoom = new Room(RoomNames.WellRoom,
            "Un viejo pozo de piedra ocupa el centro de la sala. Por una grieta del techo se cuela un hilo de luz.",
            false) { Area = new TileRect(4, 26, 17, 33) };
        var catacombs = new Room(RoomNames.Catacombs,
            "Un laberinto de túneles estrechos. Las paredes están hechas de huesos antiguos, apilados con cuidado.",
            true) { Area = new TileRect(1, 13, 21, 23) };
        var crypt = new Room(RoomNames.Crypt,
            "Ataúdes de piedra se alinean en filas silenciosas. El aire huele a polvo y a siglos de encierro.",
            true) { Area = new TileRect(52, 26, 67, 33) };
        var library = new Room(RoomNames.Library,
            "Estantes polvorientos llenos de libros que se deshacen. Sobre una mesa de lectura arden velas "
            + "que nadie ha encendido... y un diario abierto menciona una palanca.", false) { Area = new TileRect(27, 14, 44, 21) };
        var treasury = new Room(RoomNames.Treasury,
            "Una bóveda pequeña tallada en la roca viva. Aquí el rey Aldric escondió su tesoro.",
            true) { Area = new TileRect(30, 2, 41, 8) };

        var treasure = new Treasure();
        var dungeon = new Dungeon(TileMap.LoadDefault(), entrance, StartTile, treasure, seed);
        foreach (Room room in new[] { armory, greatHall, wellRoom, catacombs, crypt, library, treasury })
            dungeon.AddRoom(room);

        // ---- Conexiones (cada una es un pasillo del plano) ----
        Dungeon.ConnectRooms(entrance, Direction.East, armory);
        Dungeon.ConnectRooms(entrance, Direction.North, greatHall);
        Dungeon.ConnectRooms(greatHall, Direction.West, wellRoom);
        Dungeon.ConnectRooms(wellRoom, Direction.North, catacombs);
        (Exit toCrypt, _) = Dungeon.ConnectRooms(greatHall, Direction.East, crypt);

        var ironDoor = new Door("iron door", "Una pesada puerta de hierro negro.", IronKeyId, startsLocked: true, "door");
        Dungeon.ConnectRooms(greatHall, Direction.North, library, ironDoor);

        (Exit toTreasury, Exit fromTreasury) =
            Dungeon.ConnectRooms(library, Direction.North, treasury, hidden: true);

        dungeon.BuildCorridors(); // Crea los pasillos y pone la puerta de hierro en el suyo.

        // ---- Objetos fijos y criaturas, en cuadros fijos ----
        library.AddObject(new Lever(toTreasury, fromTreasury), LeverTile);
        treasury.AddObject(new TreasureChest(treasure, GoldenKeyId), ChestTile);

        // Dos goblins, cada uno parado en la boca de la salida que protege. Antes de tener la espada
        // solo se puede encontrar el primero: el segundo está detrás de la puerta de hierro.
        greatHall.AddCreature(new Goblin(toCrypt), CryptGoblinTile);
        library.AddCreature(new Goblin(toTreasury), TreasuryGoblinTile);

        foreach (Room darkRoom in dungeon.Rooms.Where(r => r.IsDark))
            darkRoom.AddCreature(new Grue());

        // ---- Objetos recogibles al azar ----
        // Zona libre: salas a las que se llega sin pasar ningún goblin ni la puerta.
        Room[] freeLit = { entrance, armory, greatHall, wellRoom };
        Room[] freeAll = { entrance, armory, greatHall, wellRoom, catacombs };

        var placements = new List<(Room Room, Item Item)>
        {
            (Pick(random, freeLit), new Lamp()),                              // Siempre en sala iluminada.
            (Pick(random, freeAll), new Weapon()),                            // Nunca detrás de un goblin.
            (Pick(random, freeAll), new Potion()),                            // Antes del goblin.
            (Pick(random, freeAll.Append(crypt).ToArray()),                   // Antes de la puerta.
                new Key("iron key", "Una pesada llave de hierro negro.", IronKeyId, "key")),
            (Pick(random, freeAll.Append(crypt).Append(library).ToArray()),   // Antes del cofre.
                new Key("golden key", "Una pequeña llave dorada con adornos.", GoldenKeyId, "gold key", "key")),
        };

        // Después de elegir la sala, se elige un cuadro de piso libre dentro de ella.
        foreach ((Room room, Item item) in placements)
            room.AddItem(item, PickFreeTile(random, dungeon, room));

        return dungeon;
    }

    /// <summary>Cuadro donde empieza el jugador (en la Entrada, junto a la reja).</summary>
    public static readonly Tile StartTile = new(35, 42);

    public static readonly Tile LeverTile = new(44, 15);
    public static readonly Tile ChestTile = new(35, 4);
    public static readonly Tile CryptGoblinTile = new(45, 30);     // Boca del pasillo hacia la Cripta.
    public static readonly Tile TreasuryGoblinTile = new(33, 14);  // Boca del pasaje secreto.

    /// <summary>Un cuadro de piso de la sala sin nada encima y que no es el cuadro inicial.</summary>
    private static Tile PickFreeTile(Random random, Dungeon dungeon, Room room)
    {
        List<Tile> free = room.Tiles
            .Where(t => dungeon.TileMap[t] == TileMap.Floor && t != StartTile)
            .Where(t => !dungeon.Things().Any(x => x.Thing.Position == t))
            .ToList();
        return free[random.Next(free.Count)];
    }

    private static Room Pick(Random random, IReadOnlyList<Room> rooms) => rooms[random.Next(rooms.Count)];
}

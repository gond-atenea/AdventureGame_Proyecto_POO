namespace AdventureGame.Tests;

/// <summary>El plano Data/dungeon-map.txt: formato y coherencia con las salas del juego.</summary>
public class TileMapTests
{
    [Fact]
    public void Parse_reads_floor_walls_and_entrance()
    {
        TileMap map = TileMap.Parse("1,1,1\n1,0,1\n1,2,1\n");

        Assert.Equal(3, map.Width);
        Assert.Equal(3, map.Height);
        Assert.Equal(TileMap.Floor, map[1, 1]);
        Assert.Equal(TileMap.Wall, map[0, 0]);
        Assert.Equal(TileMap.Entrance, map[1, 2]);
        Assert.True(map.IsWalkable(1, 2));
        Assert.False(map.IsWalkable(0, 0));
        Assert.False(map.IsWalkable(-1, 0));
    }

    [Theory]
    [InlineData("1,1\n1,7")]       // Valor inválido.
    [InlineData("1,1,1\n1,0")]     // Filas de distinto largo.
    [InlineData("a,1\n1,1")]       // No es un número.
    [InlineData("")]               // Vacío.
    public void Parse_rejects_invalid_maps(string text)
    {
        bool failed = false;
        try { TileMap.Parse(text); }
        catch (FormatException) { failed = true; }

        Assert.True(failed);
    }

    [Fact]
    public void Default_map_has_one_entrance_and_every_floor_tile_is_reachable_from_it()
    {
        TileMap map = TileMap.LoadDefault();
        var entrances = new List<(int X, int Y)>();
        int floors = 0;
        for (int y = 0; y < map.Height; y++)
        for (int x = 0; x < map.Width; x++)
        {
            if (map[x, y] == TileMap.Entrance) entrances.Add((x, y));
            if (map.IsWalkable(x, y)) floors++;
        }

        Assert.Equal(1, entrances.Count);

        var reached = new HashSet<(int, int)> { entrances[0] };
        var queue = new Queue<(int X, int Y)>(reached);
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            foreach ((int, int) n in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                if (map.IsWalkable(n.Item1, n.Item2) && reached.Add(n))
                    queue.Enqueue(n);
        }

        Assert.Equal(floors, reached.Count);
    }

    [Fact]
    public void Every_room_has_an_area_with_floor_inside_the_map()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(1);
        TileMap map = dungeon.TileMap!;

        foreach (Room room in dungeon.Rooms)
        {
            Assert.NotNull(room.Area);
            TileRect a = room.Area!.Value;
            Assert.True(map.IsInside(a.X0, a.Y0) && map.IsInside(a.X1, a.Y1), $"{room.Name} is outside the map");

            bool hasFloor = false;
            for (int y = a.Y0; y <= a.Y1; y++)
            for (int x = a.X0; x <= a.X1; x++)
                hasFloor |= map[x, y] == TileMap.Floor;
            Assert.True(hasFloor, $"{room.Name} has no floor");
        }
    }

    [Fact]
    public void Corridors_on_the_map_match_the_exits_of_the_game_exactly()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(1);
        var layout = new TileMapRenderer.Layout(dungeon.TileMap!, dungeon);

        // Ningún pasillo une dos salas que el juego no conecta.
        foreach (TileMapRenderer.Corridor corridor in layout.Corridors.Where(c => c.Rooms.Count == 2))
            Assert.NotNull(corridor.Exit);
        Assert.True(layout.Corridors.All(c => c.Rooms.Count <= 2));

        // Cada conexión del juego tiene exactamente un pasillo en el plano.
        foreach (Room room in dungeon.Rooms)
        foreach (Exit exit in room.AllExits)
        {
            int count = layout.Corridors.Count(c => c.Rooms.Contains(room) && c.Rooms.Contains(exit.Destination));
            Assert.True(count == 1, $"{room.Name} -> {exit.Destination.Name}: {count} corridors");
        }
    }

    [Fact]
    public void Hidden_passage_is_not_drawn_until_the_lever_is_pulled()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(6);
        var game = new Game(dungeon);
        Room library = dungeon.GetRoom(DungeonFactory.RoomNames.Library)!;
        Room treasury = dungeon.GetRoom(DungeonFactory.RoomNames.Treasury)!;
        TileMapRenderer.Corridor secret = new TileMapRenderer.Layout(dungeon.TileMap!, dungeon).Corridors
            .Single(c => c.Rooms.Contains(library) && c.Rooms.Contains(treasury));

        game.Player.Inventory.Add(new Key("iron key", "test", DungeonFactory.IronKeyId));
        foreach (string command in new[] { "north", "open door", "north" })
            game.ProcessCommand(command);

        Assert.Same(library, game.Player.CurrentRoom);
        Assert.False(secret.IsVisibleTo(game.Player));

        game.ProcessCommand("interact lever");

        Assert.True(secret.IsVisibleTo(game.Player));
    }

    [Fact]
    public void The_dungeon_exit_leads_into_the_entrance_room()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(1);
        TileMap map = dungeon.TileMap!;
        var layout = new TileMapRenderer.Layout(map, dungeon);

        TileMapRenderer.Corridor outside = layout.Corridors
            .Single(c => c.Tiles.Any(t => map[t.X, t.Y] == TileMap.Entrance));

        Assert.Contains(dungeon.StartRoom, outside.Rooms);
    }
}

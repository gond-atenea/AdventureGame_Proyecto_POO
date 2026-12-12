using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class DungeonGenerationTests
{
    private static IEnumerable<int> Seeds => Enumerable.Range(1, 300);

    private static Room RoomWith<T>(Dungeon dungeon) where T : Item =>
        dungeon.Rooms.Single(r => r.Items.OfType<T>().Any());

    [Fact]
    public void Lamp_is_always_placed_in_a_lit_room()
    {
        foreach (int seed in Seeds)
        {
            Dungeon dungeon = Dungeon.CreateBaseDungeon(seed);

            Room lampRoom = RoomWith<Lamp>(dungeon);

            Assert.False(lampRoom.IsDark, $"Seed {seed}: lamp placed in dark room {lampRoom.Name}");
        }
    }

    [Fact]
    public void Every_item_appears_exactly_once()
    {
        foreach (int seed in Seeds)
        {
            Dungeon dungeon = Dungeon.CreateBaseDungeon(seed);
            List<Item> items = dungeon.Rooms.SelectMany(r => r.Items).ToList();

            Assert.Equal(1, items.OfType<Lamp>().Count());
            Assert.Equal(1, items.OfType<Weapon>().Count());
            Assert.Equal(1, items.OfType<Potion>().Count());
            Assert.Equal(2, items.OfType<Key>().Count());
            Assert.Equal(0, items.OfType<Treasure>().Count()); // Empieza dentro del cofre.
        }
    }

    [Fact]
    public void Same_seed_produces_the_same_placement()
    {
        string Layout(int seed) => string.Join("|", Dungeon.CreateBaseDungeon(seed).Rooms
            .Select(r => r.Name + ":" + string.Join(",", r.Items.Select(i => i.Name + i.Position))));

        Assert.Equal(Layout(42), Layout(42));
    }

    [Fact]
    public void Different_seeds_produce_different_placements()
    {
        var layouts = Seeds.Take(30)
            .Select(seed => string.Join("|", Dungeon.CreateBaseDungeon(seed).Rooms
                .Select(r => r.Name + ":" + string.Join(",", r.Items.Select(i => i.Name)))))
            .Distinct()
            .Count();

        Assert.True(layouts > 1);
    }

    [Fact]
    public void All_rooms_are_connected_as_one_dungeon()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(1);
        var reached = new HashSet<Room> { dungeon.StartRoom };
        var queue = new Queue<Room>(reached);

        // Se cuentan también las puertas cerradas y los pasajes ocultos.
        while (queue.Count > 0)
        {
            foreach (Exit exit in queue.Dequeue().AllExits)
            {
                if (reached.Add(exit.Destination))
                    queue.Enqueue(exit.Destination);
            }
        }

        Assert.Equal(dungeon.Rooms.Count, reached.Count);
    }

    [Fact]
    public void Every_exit_has_a_matching_way_back()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(1);

        foreach (Room room in dungeon.Rooms)
        foreach (Exit exit in room.AllExits)
        {
            Exit back = exit.Destination.AllExits.Single(e => e.Direction == exit.Direction.Opposite());
            Assert.Same(room, back.Destination);
        }
    }

    [Fact]
    public void Items_are_placed_on_free_floor_squares_inside_their_room()
    {
        foreach (int seed in Seeds)
        {
            Dungeon dungeon = Dungeon.CreateBaseDungeon(seed);
            foreach (Room room in dungeon.Rooms)
            foreach (Item item in room.Items)
            {
                Tile tile = item.Position!.Value;
                Assert.True(room.ContainsTile(tile), $"Seed {seed}: {item.Name} outside {room.Name}");
                Assert.Equal(TileMap.Floor, dungeon.TileMap[tile]);
                Assert.Equal(1, dungeon.Things().Count(t => t.Thing.Position == tile));
            }
        }
    }

    [Fact]
    public void Every_random_dungeon_can_be_won()
    {
        foreach (int seed in Seeds)
        {
            var game = new Game(Dungeon.CreateBaseDungeon(seed));
            var bot = new AutoPlayer(game);

            bot.Play();

            Assert.True(game.State == GameState.Won,
                $"Seed {seed} could not be won:\n{string.Join("\n", bot.Log.TakeLast(5))}");
        }
    }
}

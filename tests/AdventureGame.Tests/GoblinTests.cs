using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

/// <summary>El goblin se para en la Side Room y protege la salida al este del Hall.</summary>
public class GoblinTests
{
    [Fact]
    public void Healthy_player_is_wounded_and_does_not_pass()
    {
        var world = new TestWorld();
        world.AddGoblinInSideRoom();

        ActionResult result = world.Do("go east");

        Assert.False(result.Success);
        Assert.Equal(HealthState.Wounded, world.Player.Condition);
        Assert.True(world.Player.IsAlive);
        Assert.Equal(new Tile(2, 2), world.Player.Position);
    }

    [Fact]
    public void Wounded_player_is_defeated_when_trying_again()
    {
        var world = new TestWorld();
        world.AddGoblinInSideRoom();
        world.Do("go east");

        world.Do("go east");

        Assert.False(world.Player.IsAlive);
        Assert.Equal(GameState.Defeated, world.Game.State);
    }

    [Fact]
    public void Goblin_only_blocks_its_own_square()
    {
        var world = new TestWorld();
        world.AddGoblinInSideRoom();
        world.AddLamp(carried: true, lit: true);

        Assert.True(world.Do("go north").Success);
        Assert.Equal(HealthState.Healthy, world.Player.Condition);
    }

    [Fact]
    public void Using_the_sword_next_to_the_goblin_defeats_it_and_the_exit_becomes_passable()
    {
        var world = new TestWorld();
        Goblin goblin = world.AddGoblinInSideRoom();
        world.Hall.AddItem(new Weapon());
        world.Do("take sword");

        Assert.True(world.Do("use sword").Success);
        Assert.False(goblin.IsActive);
        Assert.True(world.Do("go east").Success);
        Assert.Same(world.SideRoom, world.Player.CurrentRoom);
        Assert.Equal(HealthState.Healthy, world.Player.Condition);
    }

    [Fact]
    public void Wounded_player_can_heal_and_then_defeat_the_goblin()
    {
        var world = new TestWorld();
        world.AddGoblinInSideRoom();
        world.Hall.AddItem(new Weapon());
        world.Hall.AddItem(new Potion());
        world.DoAll("take sword", "take potion", "go east");

        world.DoAll("use potion", "use sword");

        Assert.Equal(HealthState.Healthy, world.Player.Condition);
        Assert.True(world.Do("go east").Success);
    }

    [Fact]
    public void The_sword_does_not_reach_a_goblin_that_is_not_next_to_the_player()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(6));
        game.Player.Inventory.Add(new Weapon());

        ActionResult result = game.ProcessCommand("use sword"); // En la Entrada, lejos de los goblins.

        Assert.False(result.Success);
        Assert.All(game.Dungeon.Things().Select(t => t.Thing).OfType<Goblin>(), g => Assert.True(g.IsActive));
    }

    [Fact]
    public void The_base_dungeon_has_two_goblins_and_only_one_before_the_iron_door()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(1);
        List<(Room Room, GameObject Thing)> goblins = dungeon.Things().Where(t => t.Thing is Goblin).ToList();

        Assert.Equal(2, goblins.Count);
        Assert.Contains(goblins, g => g.Room.Name == DungeonFactory.RoomNames.GreatHall);
        Assert.Contains(goblins, g => g.Room.Name == DungeonFactory.RoomNames.Library); // Detrás de la puerta.
    }

    [Fact]
    public void The_sword_is_never_behind_a_goblin()
    {
        string[] behindGoblins = { DungeonFactory.RoomNames.Crypt, DungeonFactory.RoomNames.Library, DungeonFactory.RoomNames.Treasury };

        foreach (int seed in Enumerable.Range(1, 300))
        {
            Dungeon dungeon = Dungeon.CreateBaseDungeon(seed);
            Room swordRoom = dungeon.Things().Single(t => t.Thing is Weapon).Room;
            Assert.DoesNotContain(swordRoom.Name, behindGoblins);
        }
    }
}

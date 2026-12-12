using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class MovementTests
{
    [Fact]
    public void Go_moves_the_player_one_square()
    {
        var world = new TestWorld();

        ActionResult result = world.Do("go east");

        Assert.True(result.Success);
        Assert.Equal(new Tile(3, 2), world.Player.Position);
        Assert.Same(world.SideRoom, world.Player.CurrentRoom);
        Assert.Same(world.Hall, world.Player.PreviousRoom);
        Assert.Contains("Side Room", result.Message);
    }

    [Fact]
    public void A_wall_blocks_movement_and_the_player_stays()
    {
        var world = new TestWorld();
        world.Do("east");

        ActionResult result = world.Do("go north");

        Assert.False(result.Success);
        Assert.Contains("wall", result.Message);
        Assert.Equal(new Tile(3, 2), world.Player.Position);
    }

    [Fact]
    public void A_closed_door_blocks_the_exit_until_it_is_opened()
    {
        var world = new TestWorld();

        Assert.False(world.Do("go south").Success);
        Assert.Same(world.Hall, world.Player.CurrentRoom);

        Assert.True(world.Do("open door").Success);
        world.DoAll("go south", "go south");
        Assert.Same(world.Vault, world.Player.CurrentRoom);
    }

    [Fact]
    public void Rooms_are_connected_in_both_directions()
    {
        var world = new TestWorld();

        world.DoAll("east", "west");

        Assert.Same(world.Hall, world.Player.CurrentRoom);
        Assert.Equal(new Tile(2, 2), world.Player.Position);
    }

    [Fact]
    public void Visited_rooms_are_remembered()
    {
        var world = new TestWorld();

        world.Do("east");

        Assert.True(world.Player.HasVisited(world.Hall));
        Assert.True(world.Player.HasVisited(world.SideRoom));
        Assert.False(world.Player.HasVisited(world.DarkRoom));
    }

    [Fact]
    public void Several_steps_inside_a_room_move_that_many_squares()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(6));
        Tile start = game.Player.Position;

        ActionResult result = game.ProcessCommand("west 3");

        Assert.True(result.Success);
        Assert.Equal(new Tile(start.X - 3, start.Y), game.Player.Position);
        Assert.Contains("3 step", result.Message);
    }

    [Fact]
    public void A_long_walk_stops_when_entering_another_area()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(6));
        Room entrance = game.Player.CurrentRoom;

        ActionResult result = game.ProcessCommand("north 20");

        Assert.NotSame(entrance, game.Player.CurrentRoom);
        Assert.True(game.Player.CurrentRoom.IsCorridor);
        Assert.Contains("Pasillo", result.Message);
    }

    [Fact]
    public void A_long_walk_stops_at_a_wall_after_the_steps_it_could_take()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(6));

        ActionResult result = game.ProcessCommand("east 20");

        Assert.True(result.Success);
        Assert.Contains("wall", result.Message);
        Assert.Equal(42, game.Player.Position.X); // Borde este de la Entrada.
    }
}

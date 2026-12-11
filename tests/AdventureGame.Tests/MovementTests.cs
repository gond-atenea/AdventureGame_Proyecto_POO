using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class MovementTests
{
    [Fact]
    public void Go_through_an_open_exit_moves_the_player()
    {
        var world = new TestWorld();

        ActionResult result = world.Do("go east");

        Assert.True(result.Success);
        Assert.Same(world.SideRoom, world.Player.CurrentRoom);
        Assert.Same(world.Hall, world.Player.PreviousRoom);
        Assert.Contains("Side Room", result.Message);
    }

    [Fact]
    public void Go_where_there_is_no_exit_fails_and_player_stays()
    {
        var world = new TestWorld();

        ActionResult result = world.Do("go west");

        Assert.False(result.Success);
        Assert.Same(world.Hall, world.Player.CurrentRoom);
    }

    [Fact]
    public void A_closed_door_blocks_the_exit_until_it_is_opened()
    {
        var world = new TestWorld();
        var room = new Room("Vault", "A vault.");
        var door = new Door("wooden door", "A door.", "x", startsLocked: false, "door");
        Dungeon.ConnectRooms(world.Hall, Direction.South, room, door);

        Assert.False(world.Do("go south").Success);
        Assert.Same(world.Hall, world.Player.CurrentRoom);

        Assert.True(world.Do("open door").Success);
        Assert.True(world.Do("go south").Success);
        Assert.Same(room, world.Player.CurrentRoom);
    }

    [Fact]
    public void Rooms_are_connected_in_both_directions()
    {
        var world = new TestWorld();

        world.DoAll("east", "west");

        Assert.Same(world.Hall, world.Player.CurrentRoom);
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
}

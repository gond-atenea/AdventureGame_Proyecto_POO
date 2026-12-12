using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class LeverTests
{
    private static (TestWorld World, Room Secret) WorldWithLever()
    {
        var world = new TestWorld();
        var secret = new Room("Secret Room", "Hidden.");
        (Exit forward, Exit back) = Dungeon.ConnectRooms(world.SideRoom, Direction.East, secret, hidden: true);
        world.SideRoom.AddObject(new Lever(forward, back));
        world.Do("east");
        return (world, secret);
    }

    [Fact]
    public void Hidden_passage_is_not_available_before_pulling_the_lever()
    {
        (TestWorld world, _) = WorldWithLever();

        Assert.Null(world.SideRoom.GetExit(Direction.East));
        Assert.DoesNotContain("EAST", world.Do("look").Message.Split("Salidas:")[1]);
        Assert.False(world.Do("go east").Success);
    }

    [Fact]
    public void Interacting_with_the_lever_opens_the_passage_both_ways()
    {
        (TestWorld world, Room secret) = WorldWithLever();

        Assert.True(world.Do("interact lever").Success);
        Assert.True(world.Do("go east").Success);
        Assert.Same(secret, world.Player.CurrentRoom);
        Assert.True(world.Do("go west").Success);
    }

    [Fact]
    public void Lever_works_only_once()
    {
        (TestWorld world, _) = WorldWithLever();
        world.Do("pull lever");

        Assert.False(world.Do("pull lever").Success);
    }

    [Fact]
    public void Use_lever_is_not_the_right_command()
    {
        (TestWorld world, _) = WorldWithLever();

        Assert.False(world.Do("use lever").Success);
        Assert.Null(world.SideRoom.GetExit(Direction.East));
    }
}

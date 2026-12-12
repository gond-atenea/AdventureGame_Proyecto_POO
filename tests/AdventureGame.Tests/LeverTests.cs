using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

/// <summary>La palanca de la Side Room abre el pasaje secreto hacia la Secret Room (un pasillo de 1 cuadro).</summary>
public class LeverTests
{
    private static TestWorld InSideRoom()
    {
        var world = new TestWorld();
        world.Do("go east");
        return world;
    }

    [Fact]
    public void Hidden_passage_is_not_available_before_pulling_the_lever()
    {
        TestWorld world = InSideRoom();

        Assert.Null(world.SideRoom.GetExit(Direction.East));
        Assert.DoesNotContain("EAST", world.Do("look").Message.Split("Salidas:")[1]);
        Assert.False(world.Do("go east").Success);
        ActionResult result = world.Do("d");
        Assert.False(result.Success);
        Assert.Contains("wall", result.Message); // El pasaje oculto parece una pared.
    }

    [Fact]
    public void Interacting_with_the_lever_opens_the_passage_both_ways()
    {
        TestWorld world = InSideRoom();

        Assert.True(world.Do("interact lever").Success);
        world.Do("go east");
        Assert.Same(world.SecretRoom, world.Player.CurrentRoom);
        world.Do("go west");
        Assert.Same(world.SideRoom, world.Player.CurrentRoom);

        world.DoAll("d", "d");                 // También caminando por el pasaje.
        Assert.Same(world.SecretRoom, world.Player.CurrentRoom);
    }

    [Fact]
    public void Lever_works_only_once()
    {
        TestWorld world = InSideRoom();
        world.Do("pull lever");

        Assert.False(world.Do("pull lever").Success);
    }

    [Fact]
    public void Use_lever_is_not_the_right_command()
    {
        TestWorld world = InSideRoom();

        Assert.False(world.Do("use lever").Success);
        Assert.Null(world.SideRoom.GetExit(Direction.East));
    }

    [Fact]
    public void The_lever_must_be_next_to_the_player()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(6));
        var lever = new Lever();
        Tile start = game.Player.Position;
        game.Player.CurrentRoom.AddObject(lever, new Tile(start.X - 5, start.Y));

        ActionResult result = game.ProcessCommand("interact lever");

        Assert.False(result.Success);
        Assert.Contains("too far", result.Message);
        Assert.False(lever.IsActivated);
    }
}

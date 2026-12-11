namespace AdventureGame.Tests;

/// <summary>BONO: comando MAP.</summary>
public class MapTests
{
    private static Game NewGame() => new(Dungeon.CreateBaseDungeon(6));

    [Fact]
    public void Map_shows_the_current_room_and_unexplored_neighbours()
    {
        Game game = NewGame();

        ActionResult result = game.ProcessCommand("map");

        Assert.True(result.Success);
        Assert.Contains("*Entrance", result.Message);
        Assert.Contains("?", result.Message);
        Assert.DoesNotContain("Treasury", result.Message);
        Assert.DoesNotContain("Great Hall", result.Message); // Conocida pero no visitada: "?".
    }

    [Fact]
    public void Map_grows_as_the_player_explores()
    {
        Game game = NewGame();
        game.ProcessCommand("north");
        game.ProcessCommand("west");

        string map = game.ProcessCommand("map").Message;

        Assert.Contains("Entrance", map);
        Assert.Contains("Great Hall", map);
        Assert.Contains("*Well Room", map);
        Assert.Contains("---", map);
        Assert.Contains("|", map);
    }

    [Fact]
    public void Map_does_not_count_as_a_turn_in_a_lit_room()
    {
        Game game = NewGame();

        game.ProcessCommand("map");

        Assert.Equal(GameState.Playing, game.State);
        Assert.Same(game.Dungeon.StartRoom, game.Player.CurrentRoom);
    }
}

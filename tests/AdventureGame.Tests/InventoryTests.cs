using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class InventoryTests
{
    [Fact]
    public void Take_moves_the_item_from_the_room_to_the_inventory()
    {
        var world = new TestWorld();
        var sword = new Weapon();
        world.Hall.AddItem(sword);

        ActionResult result = world.Do("take sword");

        Assert.True(result.Success);
        Assert.True(world.Player.Inventory.Contains(sword));
        Assert.DoesNotContain(sword, world.Hall.Items); // Nunca en los dos lugares.
    }

    [Fact]
    public void Drop_moves_the_item_from_the_inventory_to_the_room()
    {
        var world = new TestWorld();
        var sword = new Weapon();
        world.Hall.AddItem(sword);
        world.Do("take sword");

        world.Do("east");
        ActionResult result = world.Do("drop sword");

        Assert.True(result.Success);
        Assert.False(world.Player.Inventory.Contains(sword));
        Assert.Contains(sword, world.SideRoom.Items);
        Assert.DoesNotContain(sword, world.Hall.Items);
    }

    [Fact]
    public void Take_an_item_that_is_not_here_fails()
    {
        var world = new TestWorld();

        ActionResult result = world.Do("take sword");

        Assert.False(result.Success);
        Assert.True(world.Player.Inventory.IsEmpty);
    }

    [Fact]
    public void Take_an_item_twice_fails_the_second_time()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Potion());
        world.Do("take potion");

        ActionResult result = world.Do("take potion");

        Assert.False(result.Success);
        Assert.Equal(1, world.Player.Inventory.Items.Count);
    }

    [Fact]
    public void Fixed_objects_cannot_be_taken()
    {
        var world = new TestWorld();
        world.Hall.AddObject(new Lever());

        ActionResult result = world.Do("take lever");

        Assert.False(result.Success);
        Assert.True(world.Player.Inventory.IsEmpty);
    }

    [Fact]
    public void Drop_an_item_not_carried_fails()
    {
        var world = new TestWorld();

        Assert.False(world.Do("drop lamp").Success);
    }

    [Fact]
    public void Inventory_lists_carried_items()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Weapon());
        world.Hall.AddItem(new Potion());
        world.DoAll("take sword", "take potion");

        ActionResult result = world.Do("inventory");

        Assert.Contains("SWORD", result.Message);
        Assert.Contains("POTION", result.Message);
    }

    [Fact]
    public void Items_can_be_referred_to_by_alias()
    {
        var world = new TestWorld();
        world.AddLamp();

        Assert.True(world.Do("take lantern").Success);
    }

    // ---- Alcance: hay que estar al lado (en cruz) ----

    private static (Game Game, Weapon Sword) EntranceWithSwordAt(int dx, int dy)
    {
        var game = new Game(Dungeon.CreateBaseDungeon(6));
        var sword = new Weapon();
        Tile start = game.Player.Position;
        game.Player.CurrentRoom.AddItem(sword, new Tile(start.X + dx, start.Y + dy));
        return (game, sword);
    }

    [Fact]
    public void An_item_far_away_in_the_same_room_is_too_far_to_take()
    {
        (Game game, Weapon sword) = EntranceWithSwordAt(-4, -2);

        ActionResult result = game.ProcessCommand("take sword");

        Assert.False(result.Success);
        Assert.Contains("too far", result.Message);
        Assert.False(game.Player.Inventory.Contains(sword));
    }

    [Fact]
    public void Walking_next_to_an_item_lets_the_player_take_it()
    {
        (Game game, Weapon sword) = EntranceWithSwordAt(-4, -2);

        game.ProcessCommand("west 4");
        game.ProcessCommand("north");          // Queda justo al sur de la espada.

        Assert.True(game.ProcessCommand("take sword").Success);
        Assert.True(game.Player.Inventory.Contains(sword));
        Assert.Null(sword.Position);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(0, -1)]
    [InlineData(0, 0)]
    public void Items_north_south_east_west_or_under_the_player_are_in_reach(int dx, int dy)
    {
        (Game game, _) = EntranceWithSwordAt(dx, dy);

        Assert.True(game.ProcessCommand("take sword").Success);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, -1)]
    public void Diagonal_items_are_not_in_reach(int dx, int dy)
    {
        (Game game, _) = EntranceWithSwordAt(dx, dy);

        Assert.False(game.ProcessCommand("take sword").Success);
    }

    [Fact]
    public void An_item_next_to_the_player_in_the_neighbouring_room_is_in_reach()
    {
        var world = new TestWorld();
        var potion = new Potion();
        world.SideRoom.AddItem(potion); // Un cuadro al este del Hall.

        Assert.True(world.Do("take potion").Success);
        Assert.DoesNotContain(potion, world.SideRoom.Items);
    }

    [Fact]
    public void A_dropped_item_stays_on_the_players_square()
    {
        var world = new TestWorld();
        var sword = new Weapon();
        world.Hall.AddItem(sword);
        world.DoAll("take sword", "east", "drop sword");

        Assert.Equal(new Tile(3, 2), sword.Position);
    }
}

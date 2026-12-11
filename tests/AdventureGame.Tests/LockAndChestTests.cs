using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class LockAndChestTests
{
    private static (TestWorld World, TreasureChest Chest, Key Key) WorldWithChest()
    {
        var world = new TestWorld();
        var chest = new TreasureChest(world.Treasure, "golden");
        world.SideRoom.AddObject(chest);
        var key = new Key("golden key", "A key.", "golden", "key");
        world.Hall.AddItem(key);
        return (world, chest, key);
    }

    [Fact]
    public void Locked_chest_cannot_be_opened_without_the_key()
    {
        (TestWorld world, TreasureChest chest, _) = WorldWithChest();
        world.Do("east");

        ActionResult result = world.Do("open chest");

        Assert.False(result.Success);
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
    }

    [Fact]
    public void Wrong_key_does_not_unlock_the_chest()
    {
        (TestWorld world, TreasureChest chest, _) = WorldWithChest();
        world.Hall.AddItem(new Key("iron key", "Another key.", "iron"));
        world.DoAll("take iron key", "east");

        Assert.False(world.Do("open chest").Success);
        Assert.True(chest.IsLocked);
    }

    [Fact]
    public void Treasure_cannot_be_taken_while_inside_the_closed_chest()
    {
        (TestWorld world, _, _) = WorldWithChest();
        world.Do("east");

        Assert.False(world.Do("take treasure").Success);
        Assert.False(world.Treasure.IsCollected);
    }

    [Fact]
    public void Opening_the_chest_with_the_key_unlocks_it_and_places_the_treasure_in_the_room()
    {
        (TestWorld world, TreasureChest chest, Key key) = WorldWithChest();
        world.DoAll("take golden key", "east");

        ActionResult result = world.Do("open chest");

        Assert.True(result.Success);
        Assert.False(chest.IsLocked);
        Assert.True(chest.IsOpen);
        Assert.Contains(world.Treasure, world.SideRoom.Items);
        Assert.True(world.Player.Inventory.Contains(key)); // La llave no se consume.
        Assert.Equal(GameState.Playing, world.Game.State); // Abrir no es ganar.
    }

    [Fact]
    public void Taking_the_treasure_wins_the_game()
    {
        (TestWorld world, _, _) = WorldWithChest();
        world.DoAll("take golden key", "east", "open chest");

        ActionResult result = world.Do("take treasure");

        Assert.True(result.Success);
        Assert.True(world.Treasure.IsCollected);
        Assert.Equal(GameState.Won, world.Game.State);
    }

    [Fact]
    public void Opening_an_open_chest_again_fails()
    {
        (TestWorld world, _, _) = WorldWithChest();
        world.DoAll("take golden key", "east", "open chest");

        Assert.False(world.Do("open chest").Success);
    }

    [Fact]
    public void Things_that_are_not_openable_cannot_be_opened()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Weapon());

        Assert.False(world.Do("open sword").Success);
        Assert.False(world.Do("open banana").Success);
    }
}

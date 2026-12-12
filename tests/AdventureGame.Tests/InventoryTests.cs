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
}

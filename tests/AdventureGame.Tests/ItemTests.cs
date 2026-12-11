using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class ItemTests
{
    [Fact]
    public void Use_key_is_rejected_because_keys_are_not_usable()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Key("iron key", "A key.", "iron", "key"));
        world.Do("take key");

        ActionResult result = world.Do("use key");

        Assert.False(result.Success);
        Assert.Contains("OPEN", result.Message);
    }

    [Fact]
    public void Use_an_item_that_is_not_carried_fails()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Potion());

        Assert.False(world.Do("use potion").Success);
    }

    [Fact]
    public void Potion_heals_a_wounded_player_and_is_consumed()
    {
        var world = new TestWorld();
        var potion = new Potion();
        world.Hall.AddItem(potion);
        world.Do("take potion");
        world.Player.Wound();

        ActionResult result = world.Do("use potion");

        Assert.True(result.Success);
        Assert.Equal(HealthState.Healthy, world.Player.Condition);
        Assert.False(world.Player.Inventory.Contains(potion));
    }

    [Fact]
    public void Potion_is_not_wasted_on_a_healthy_player()
    {
        var world = new TestWorld();
        var potion = new Potion();
        world.Hall.AddItem(potion);
        world.Do("take potion");

        ActionResult result = world.Do("use potion");

        Assert.False(result.Success);
        Assert.True(world.Player.Inventory.Contains(potion));
    }

    [Fact]
    public void Lamp_toggles_on_and_off()
    {
        var world = new TestWorld();
        Lamp lamp = world.AddLamp();
        world.Do("take lamp");

        world.Do("use lamp");
        Assert.True(lamp.IsLit);

        world.Do("use lamp");
        Assert.False(lamp.IsLit);
    }

    [Fact]
    public void Sword_with_no_enemy_does_nothing()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Weapon());
        world.Do("take sword");

        Assert.False(world.Do("use sword").Success);
    }
}

using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

/// <summary>
/// Corrección del profesor #1: una lámpara encendida ilumina la sala donde está,
/// ya sea en el inventario del jugador o EN EL SUELO.
/// </summary>
public class LightingTests
{
    [Fact]
    public void Dark_room_without_light_is_not_illuminated()
    {
        var world = new TestWorld();

        Assert.False(world.DarkRoom.IsIlluminatedFor(world.Player));
    }

    [Fact]
    public void Lit_rooms_are_illuminated_without_a_lamp()
    {
        var world = new TestWorld();

        Assert.True(world.Hall.IsIlluminatedFor(world.Player));
    }

    [Fact]
    public void Carried_lit_lamp_illuminates_a_dark_room()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: true);

        Assert.True(world.DarkRoom.IsIlluminatedFor(world.Player));
    }

    [Fact]
    public void Carried_lamp_that_is_off_does_not_illuminate()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: false);

        Assert.False(world.DarkRoom.IsIlluminatedFor(world.Player));
    }

    [Fact]
    public void Dropped_lit_lamp_keeps_illuminating_the_room_where_it_lies()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: true);
        world.Do("north");

        world.Do("drop lamp");

        Assert.True(world.Player.Inventory.IsEmpty);
        Assert.True(world.DarkRoom.IsIlluminatedFor(world.Player));
        Assert.DoesNotContain("completamente oscuro", world.Do("look").Message);
    }

    [Fact]
    public void Lamp_left_on_the_floor_still_lights_the_room_when_the_player_returns()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: true);
        world.DoAll("north", "drop lamp", "south");

        ActionResult result = world.Do("north");

        Assert.True(result.Success);
        Assert.True(world.Player.IsAlive);
        Assert.DoesNotContain("completamente oscuro", result.Message);
        Assert.True(world.Do("look").Success);
    }

    [Fact]
    public void Lamp_that_is_off_on_the_floor_does_not_illuminate()
    {
        var world = new TestWorld();
        world.DarkRoom.AddItem(new Lamp());

        Assert.False(world.DarkRoom.IsIlluminatedFor(world.Player));
    }
}

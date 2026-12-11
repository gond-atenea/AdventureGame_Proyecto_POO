using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

/// <summary>
/// Corrección del profesor #2: distinguir entre
///   - un comando INVÁLIDO (mal formado): se rechaza y el Grue no hace nada, y
///   - una acción RECONOCIDA que no se puede completar: igual despierta al Grue.
/// </summary>
public class DarknessRuleTests
{
    /// <summary>Lleva al jugador a la sala oscura, sin luz.</summary>
    private static TestWorld InDarkRoom()
    {
        var world = new TestWorld();
        world.Do("north");
        Assert.Same(world.DarkRoom, world.Player.CurrentRoom);
        Assert.True(world.Player.IsAlive); // Entrar a una sala oscura no mata.
        return world;
    }

    [Theory]
    [InlineData("dance")]
    [InlineData("go up")]
    [InlineData("take")]
    [InlineData("")]
    [InlineData("look at everything")]
    public void Invalid_commands_in_the_dark_do_not_wake_the_grue(string input)
    {
        TestWorld world = InDarkRoom();

        ActionResult result = world.Do(input);

        Assert.False(result.Success);
        Assert.True(world.Player.IsAlive);
        Assert.Equal(GameState.Playing, world.Game.State);
    }

    [Theory]
    [InlineData("take sword")]      // No hay espada: la acción no se podría completar.
    [InlineData("go west")]         // No hay salida al oeste.
    [InlineData("open chest")]      // No hay cofre.
    [InlineData("use potion")]      // No lleva poción.
    [InlineData("look")]
    [InlineData("inventory")]
    [InlineData("map")]
    public void Well_formed_actions_in_the_dark_are_fatal_even_if_they_could_not_succeed(string input)
    {
        TestWorld world = InDarkRoom();

        ActionResult result = world.Do(input);

        Assert.False(world.Player.IsAlive);
        Assert.Equal(GameState.Defeated, world.Game.State);
        Assert.Contains("grue", result.Message);
    }

    [Fact]
    public void Going_back_to_the_previous_room_is_safe()
    {
        TestWorld world = InDarkRoom();

        ActionResult result = world.Do("south");

        Assert.True(result.Success);
        Assert.True(world.Player.IsAlive);
        Assert.Same(world.Hall, world.Player.CurrentRoom);
    }

    [Fact]
    public void Quit_and_help_are_safe_in_the_dark()
    {
        TestWorld world = InDarkRoom();

        Assert.True(world.Do("help").Success);
        Assert.True(world.Player.IsAlive);

        world.Do("quit");
        Assert.Equal(GameState.Quit, world.Game.State);
        Assert.True(world.Player.IsAlive);
    }

    [Fact]
    public void Lighting_a_carried_lamp_is_safe_and_lights_the_room()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: false);
        world.Do("north");

        ActionResult result = world.Do("use lamp");

        Assert.True(result.Success);
        Assert.True(world.Player.IsAlive);
        Assert.True(world.Do("look").Success);
        Assert.True(world.Player.IsAlive);
    }

    [Fact]
    public void Using_a_lamp_that_is_not_carried_is_fatal()
    {
        TestWorld world = InDarkRoom();

        world.Do("use lamp");

        Assert.False(world.Player.IsAlive);
    }

    [Fact]
    public void Entering_a_dark_room_with_a_lit_lamp_is_safe()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: true);

        world.DoAll("north", "look", "inventory");

        Assert.True(world.Player.IsAlive);
    }

    [Fact]
    public void Turning_the_lamp_off_in_the_dark_completes_and_the_danger_starts_on_the_next_command()
    {
        var world = new TestWorld();
        Lamp lamp = world.AddLamp(carried: true, lit: true);
        world.Do("north");

        ActionResult switchOff = world.Do("use lamp");

        Assert.True(switchOff.Success);
        Assert.False(lamp.IsLit);
        Assert.True(world.Player.IsAlive); // No es derrota inmediata.

        world.Do("look");
        Assert.False(world.Player.IsAlive);
    }

    [Fact]
    public void Dropping_a_lit_lamp_in_the_dark_is_never_dangerous_because_it_keeps_lighting_the_room()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: true);
        world.Do("north");

        world.DoAll("drop lamp", "look", "inventory");

        Assert.True(world.Player.IsAlive);
    }

    [Fact]
    public void Dropping_an_unlit_lamp_in_the_dark_is_an_unsafe_action()
    {
        var world = new TestWorld();
        world.AddLamp(carried: true, lit: false);
        world.Do("north");

        world.Do("drop lamp");

        Assert.False(world.Player.IsAlive);
    }

    [Fact]
    public void Dark_room_without_a_grue_is_not_deadly()
    {
        var world = new TestWorld();
        var quietDark = new Room("Quiet Dark", "No grue here.", isDark: true);
        Dungeon.ConnectRooms(world.Hall, Direction.South, quietDark);
        world.Do("south");

        world.Do("look");

        Assert.True(world.Player.IsAlive);
    }

    [Fact]
    public void Commands_are_ignored_after_the_game_is_over()
    {
        TestWorld world = InDarkRoom();
        world.Do("look");

        ActionResult result = world.Do("south");

        Assert.False(result.Success);
        Assert.Same(world.DarkRoom, world.Player.CurrentRoom);
    }
}

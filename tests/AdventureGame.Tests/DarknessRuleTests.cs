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
        world.Do("west"); // Quiet Dark: oscura, pero sin Grue.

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

    // ---- Volver por el camino de entrada, cuadro por cuadro ----

    /// <summary>
    /// Sala oscura de 5 cuadros (y=1) sobre un pasillo (3,2) y una sala iluminada (3,3) donde empieza el jugador
    /// con la lámpara encendida.
    /// </summary>
    private static (Game Game, Lamp Lamp) LongDarkRoom()
    {
        const string plan = "1,1,1,1,1,1,1\n1,0,0,0,0,0,1\n1,1,1,0,1,1,1\n1,1,1,0,1,1,1\n1,1,1,1,1,1,1\n";
        var lit = new Room("Lit", "Lit.") { Area = new TileRect(3, 3, 3, 3) };
        var dark = new Room("Long Dark", "Dark.", isDark: true) { Area = new TileRect(1, 1, 5, 1) };
        var dungeon = new Dungeon(TileMap.Parse(plan), lit, new Tile(3, 3), new Treasure());
        dungeon.AddRoom(dark);
        Dungeon.ConnectRooms(lit, Direction.North, dark);
        dungeon.BuildCorridors();
        dark.AddCreature(new Grue());

        var game = new Game(dungeon);
        var lamp = new Lamp();
        game.Player.Inventory.Add(lamp);
        lamp.Use(game.Player);
        return (game, lamp);
    }

    [Fact]
    public void Walking_back_along_the_way_in_is_safe_even_after_the_lamp_goes_off()
    {
        (Game game, Lamp lamp) = LongDarkRoom();
        foreach (string command in new[] { "w", "w", "a 2" })
            game.ProcessCommand(command);
        game.ProcessCommand("use lamp"); // Se apaga a 2 cuadros de la entrada.
        Assert.False(lamp.IsLit);

        game.ProcessCommand("d 2");      // Desanda el camino dentro de la sala.
        game.ProcessCommand("s");        // Sale por donde entró.

        Assert.True(game.Player.IsAlive);
        Assert.True(game.Player.CurrentRoom.IsCorridor);
    }

    [Fact]
    public void Stepping_off_the_way_in_while_in_the_dark_is_fatal()
    {
        (Game game, _) = LongDarkRoom();
        foreach (string command in new[] { "w", "w", "a 2", "use lamp" })
            game.ProcessCommand(command);

        game.ProcessCommand("d 3"); // El tercer paso ya no es el camino de regreso.

        Assert.False(game.Player.IsAlive);
    }

    [Fact]
    public void Go_back_to_the_room_you_came_from_is_safe_after_walking_in_through_a_corridor()
    {
        (Game game, Lamp lamp) = LongDarkRoom();
        foreach (string command in new[] { "w", "w", "use lamp" }) // Entra caminando y apaga la lámpara.
            game.ProcessCommand(command);
        Assert.False(lamp.IsLit);

        ActionResult result = game.ProcessCommand("go south");

        Assert.True(game.Player.IsAlive);
        Assert.Equal("Lit", game.Player.CurrentRoom.Name);
        Assert.True(result.Success);
    }

    [Fact]
    public void Go_into_the_dark_and_step_back_on_foot_is_also_safe()
    {
        var world = new TestWorld();
        world.Do("go north"); // Dark Room, sin luz.

        world.Do("s");        // Un paso atrás, al cuadro por donde entró.

        Assert.True(world.Player.IsAlive);
        Assert.Same(world.Hall, world.Player.CurrentRoom);
    }
}


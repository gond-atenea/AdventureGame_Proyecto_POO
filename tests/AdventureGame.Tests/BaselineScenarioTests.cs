namespace AdventureGame.Tests;

/// <summary>
/// Escenario de demostración (el mismo que se muestra en el video demo, ver README.MD).
/// Usa la semilla 6:  lamp = Sala del Pozo, sword = Gran Salón, potion = Catacumbas (oscura),
///                    iron key = Cripta (oscura, detrás del goblin), golden key = Biblioteca.
/// </summary>
public class BaselineScenarioTests
{
    public const int DemoSeed = 6;

    /// <summary>Comandos del escenario y una parte del texto esperado en cada respuesta.</summary>
    public static readonly (string Command, string Expect)[] WinningScenario =
    {
        ("look", "Entrada"),
        ("dance", "don't know"),                 // Comando inválido.
        ("go north", "Gran Salón"),
        ("take sword", "Taken: sword"),
        ("go west", "Sala del Pozo"),
        ("take lamp", "Taken: lamp"),
        ("inventory", "lámpara de latón, apagada"),
        ("go north", "completamente oscuro"),    // Catacumbas: oscura, lámpara apagada.
        ("go south", "Sala del Pozo"),           // Volver atrás es seguro.
        ("go north", "completamente oscuro"),
        ("use lamp", "switch the lamp on"),      // Encender la lámpara que llevo es seguro.
        ("look", "Catacumbas"),
        ("take potion", "Taken: potion"),
        ("drop lamp", "Dropped: lamp"),
        ("look", "lámpara de latón, encendida"), // La lámpara en el suelo SIGUE iluminando.
        ("take lamp", "Taken: lamp"),
        ("go south", "Sala del Pozo"),
        ("go east", "Gran Salón"),
        ("go east", "WOUNDED"),                  // El goblin hiere al jugador sano.
        ("use potion", "wounds close"),
        ("use sword", "cowers"),                 // El goblin queda inactivo.
        ("go east", "Cripta"),
        ("take iron key", "Taken: iron key"),
        ("use key", "can't use"),                // Las llaves no son IUsable.
        ("go west", "Gran Salón"),
        ("go north", "closed"),                  // Puerta cerrada con llave.
        ("open door", "unlock the iron door"),
        ("go north", "Biblioteca"),
        ("take golden key", "Taken: golden key"),
        ("go north", "can't go north"),          // Pasaje todavía oculto.
        ("interact lever", "hidden passage"),
        ("map", "Sala: Biblioteca"),              // BONO.
        ("go north", "Cámara del Tesoro"),
        ("take treasure", "no treasure here"),   // Sigue dentro del cofre.
        ("open chest", "unlock the chest"),
        ("take treasure", "gather up the treasure"),
    };

    [Fact]
    public void Demo_seed_has_the_expected_layout()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(DemoSeed);

        Assert.NotNull(dungeon.GetRoom(DungeonFactory.RoomNames.WellRoom)!.FindItem("lamp"));
        Assert.NotNull(dungeon.GetRoom(DungeonFactory.RoomNames.GreatHall)!.FindItem("sword"));
        Assert.NotNull(dungeon.GetRoom(DungeonFactory.RoomNames.Catacombs)!.FindItem("potion"));
        Assert.NotNull(dungeon.GetRoom(DungeonFactory.RoomNames.Crypt)!.FindItem("iron key"));
        Assert.NotNull(dungeon.GetRoom(DungeonFactory.RoomNames.Library)!.FindItem("golden key"));
    }

    [Fact]
    public void Baseline_demonstration_scenario_ends_in_victory()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(DemoSeed));

        foreach ((string command, string expect) in WinningScenario)
        {
            ActionResult result = game.ProcessCommand(command);
            Assert.True(result.Message.Contains(expect),
                $"'{command}' -> expected '{expect}' but got:\n{result.Message}");
        }

        Assert.Equal(GameState.Won, game.State);
        Assert.Contains("VICTORIA", game.EndMessage);
    }

    [Fact]
    public void Defeat_by_the_grue_scenario()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(DemoSeed));

        game.ProcessCommand("go north");
        game.ProcessCommand("go west");
        game.ProcessCommand("go north");                       // Catacombs sin lámpara.
        ActionResult result = game.ProcessCommand("take potion"); // Acción válida en la oscuridad.

        Assert.Contains("eaten by a grue", result.Message);
        Assert.Equal(GameState.Defeated, game.State);
    }

    [Fact]
    public void Defeat_by_the_goblin_scenario()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(DemoSeed));

        game.ProcessCommand("go north");
        game.ProcessCommand("go east");                       // Herido.
        ActionResult result = game.ProcessCommand("go east"); // Derrotado.

        Assert.Contains("defeated by the goblin", result.Message);
        Assert.Equal(GameState.Defeated, game.State);
    }
}

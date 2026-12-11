namespace AdventureGame.Tests;

/// <summary>
/// Escenario de demostración (el mismo que se muestra en el video demo, ver README.MD).
/// Usa la semilla 6:  lamp = Well Room, sword = Great Hall, potion = Catacombs (oscura),
///                    iron key = Crypt (oscura, detrás del goblin), golden key = Library.
/// </summary>
public class BaselineScenarioTests
{
    public const int DemoSeed = 6;

    /// <summary>Comandos del escenario y una parte del texto esperado en cada respuesta.</summary>
    public static readonly (string Command, string Expect)[] WinningScenario =
    {
        ("look", "Entrance"),
        ("dance", "don't know"),                 // Comando inválido.
        ("go north", "Great Hall"),
        ("take sword", "Taken: sword"),
        ("go west", "Well Room"),
        ("take lamp", "Taken: lamp"),
        ("inventory", "brass lamp (off)"),
        ("go north", "pitch black"),             // Catacombs: oscura, lámpara apagada.
        ("go south", "Well Room"),               // Volver atrás es seguro.
        ("go north", "pitch black"),
        ("use lamp", "switch the lamp on"),      // Encender la lámpara que llevo es seguro.
        ("look", "Catacombs"),
        ("take potion", "Taken: potion"),
        ("drop lamp", "Dropped: lamp"),
        ("look", "brass lamp (lit)"),            // La lámpara en el suelo SIGUE iluminando.
        ("take lamp", "Taken: lamp"),
        ("go south", "Well Room"),
        ("go east", "Great Hall"),
        ("go east", "WOUNDED"),                  // El goblin hiere al jugador sano.
        ("use potion", "wounds close"),
        ("use sword", "cowers"),                 // El goblin queda inactivo.
        ("go east", "Crypt"),
        ("take iron key", "Taken: iron key"),
        ("use key", "can't use"),                // Las llaves no son IUsable.
        ("go west", "Great Hall"),
        ("go north", "closed"),                  // Puerta cerrada con llave.
        ("open door", "unlock the iron door"),
        ("go north", "Library"),
        ("take golden key", "Taken: golden key"),
        ("go north", "can't go north"),          // Pasaje todavía oculto.
        ("interact lever", "hidden passage"),
        ("map", "Room: Library"),                 // BONO.
        ("go north", "Treasury"),
        ("take treasure", "no treasure here"),   // Sigue dentro del cofre.
        ("open chest", "unlock the chest"),
        ("take treasure", "gather up the treasure"),
    };

    [Fact]
    public void Demo_seed_has_the_expected_layout()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(DemoSeed);

        Assert.NotNull(dungeon.GetRoom("Well Room")!.FindItem("lamp"));
        Assert.NotNull(dungeon.GetRoom("Great Hall")!.FindItem("sword"));
        Assert.NotNull(dungeon.GetRoom("Catacombs")!.FindItem("potion"));
        Assert.NotNull(dungeon.GetRoom("Crypt")!.FindItem("iron key"));
        Assert.NotNull(dungeon.GetRoom("Library")!.FindItem("golden key"));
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
        Assert.Contains("VICTORY", game.EndMessage);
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

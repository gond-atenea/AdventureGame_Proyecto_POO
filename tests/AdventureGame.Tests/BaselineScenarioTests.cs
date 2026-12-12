namespace AdventureGame.Tests;

/// <summary>
/// Escenario de demostración de referencia del GDD (sección 9, pasos 1 a 15), el mismo del video demo
/// (ver README.MD). Usa la semilla 6:
///   lamp = Sala del Pozo, sword = Gran Salón, potion = Catacumbas (oscura),
///   iron key = Cripta (oscura, detrás del goblin), golden key = Biblioteca.
/// El recorrido evita soltar la lámpara a oscuras y los objetivos inválidos a oscuras, así que es válido
/// tanto con la regla de la lámpara del GDD como con la de la retroalimentación del profesor.
/// </summary>
public class BaselineScenarioTests
{
    public const int DemoSeed = 6;

    /// <summary>Comandos del escenario, texto esperado en cada respuesta y paso del GDD que demuestra.</summary>
    public static readonly (string Command, string Expect)[] WinningScenario =
    {
        // 1. Iniciar el juego (la partida ya empezó en la Entrada).
        ("look", "Entrada"),
        // 3. Movimiento inválido.
        ("go west", "can't go west"),
        // 2. Moverse por varias salas.
        ("go east", "Armería"),
        ("go west", "Entrada"),
        ("go north", "Gran Salón"),
        ("go west", "Sala del Pozo"),
        // 4. Entrar a una sala oscura sin luz, recibir la advertencia y volver por donde entraste.
        ("go north", "completamente oscuro"),
        ("go south", "Sala del Pozo"),
        // 5. Tomar la lámpara, encenderla, explorar la sala oscura, apagarla y volver a encenderla.
        ("take lamp", "Taken: lamp"),
        ("use lamp", "switch the lamp on"),
        ("go north", "Catacumbas"),
        ("look", "poción curativa"),
        ("use lamp", "switch the lamp off"),
        ("use lamp", "switch the lamp on"),      // Seguro: es la lámpara que llevas.
        // 6. Tomar, ver y soltar objetos del inventario.
        ("take potion", "Taken: potion"),
        ("inventory", "POTION"),
        ("go south", "Sala del Pozo"),
        ("drop potion", "Dropped: potion"),
        ("look", "poción curativa"),
        ("take potion", "Taken: potion"),
        // 7. Encontrar al goblin al intentar su salida y quedar herido.
        ("go east", "Gran Salón"),
        ("take sword", "Taken: sword"),
        ("go east", "WOUNDED"),
        // 8. Usar la poción para volver a estar sano.
        ("use potion", "wounds close"),
        // 9. Usar el arma contra el goblin y pasar por su salida.
        ("use sword", "cowers"),
        ("go east", "Cripta"),
        ("take iron key", "Taken: iron key"),
        ("go west", "Gran Salón"),
        ("go north", "closed"),                  // La puerta de hierro bloquea el paso.
        ("open door", "unlock the iron door"),
        ("go north", "Biblioteca"),
        // 10. Interactuar con la palanca para abrir el pasaje.
        ("go north", "can't go north"),          // Todavía no hay pasaje.
        ("interact lever", "hidden passage"),
        ("map", "Sala: Biblioteca"),             // BONO: mapa completo.
        // 11. Intentar abrir el cofre sin la llave.
        ("go north", "Cámara del Tesoro"),
        ("take treasure", "no treasure here"),   // El tesoro sigue dentro del cofre.
        ("open chest", "locked"),
        // 12. Conseguir la llave compatible.
        ("go south", "Biblioteca"),
        ("take golden key", "Taken: golden key"),
        ("go north", "Cámara del Tesoro"),
        // 13. Abrir el cofre.
        ("open chest", "unlock the chest"),
        // 14. TAKE TREASURE para ganar.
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
    public void Quit_in_a_separate_run()
    {
        // 15. Salir del juego normalmente en una partida aparte.
        var game = new Game(Dungeon.CreateBaseDungeon(DemoSeed));

        ActionResult result = game.ProcessCommand("quit");

        Assert.True(result.Success);
        Assert.Equal(GameState.Quit, game.State);
        Assert.True(game.Player.IsAlive);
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

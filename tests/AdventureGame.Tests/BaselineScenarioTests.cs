namespace AdventureGame.Tests;

/// <summary>
/// Escenario de demostración de referencia del GDD (sección 9, pasos 1 a 15), el mismo del video demo
/// (ver README.MD). Usa GO para pasar de una sala a otra y W/A/S/D para caminar dentro de ellas.
/// Semilla 367: lamp y potion = Armería, sword = Gran Salón, iron key = Cripta (oscura, detrás del
/// primer goblin), golden key = Biblioteca (detrás de la puerta de hierro).
/// El recorrido evita soltar la lámpara a oscuras y los objetivos inválidos a oscuras.
/// </summary>
public class BaselineScenarioTests
{
    public const int DemoSeed = 367;

    /// <summary>Comandos del escenario y una parte del texto esperado en cada respuesta.</summary>
    public static readonly (string Command, string Expect)[] WinningScenario =
    {
        // 1. Iniciar el juego.
        ("look", "Entrada"),
        // 3. Movimiento inválido: no hay salida al oeste.
        ("go west", "can't go west"),
        // 2. Moverse por varias salas (GO) y caminar dentro de ellas (W/A/S/D).
        ("go east", "Armería"),
        ("d 13", "POTION"),
        ("w", "LAMP"),
        // 6. Tomar, ver y soltar objetos (hay que estar al lado).
        ("take lamp", "Taken: lamp"),
        ("take potion", "Taken: potion"),
        ("inventory", "POTION"),
        ("drop potion", "Dropped: potion"),
        ("look", "poción curativa"),
        ("take potion", "Taken: potion"),
        ("go west", "Entrada"),
        ("go north", "Gran Salón"),
        ("w 5", "SWORD"),
        ("take sword", "Taken: sword"),
        // 7. El goblin protege la salida al este: intentar pasar hiere al jugador.
        ("go east", "WOUNDED"),
        // 8. La poción cura.
        ("use potion", "wounds close"),
        // 9. Junto al goblin, la espada lo derrota, y se pasa por su salida.
        ("d 10", "GOBLIN"),
        ("use sword", "cowers"),
        ("go east", "completamente oscuro"),
        // 4. Sala oscura sin luz: volver por donde se entró es seguro.
        ("go west", "Gran Salón"),
        // 5. Encender la lámpara, explorar, apagarla y volver a encenderla.
        ("use lamp", "switch the lamp on"),
        ("go east", "Cripta"),
        ("look", "IRON KEY"),
        ("use lamp", "switch the lamp off"),
        ("use lamp", "switch the lamp on"),
        ("s", "IRON KEY"),
        ("take iron key", "Taken: iron key"),
        // Puerta de hierro: hay que caminar hasta ella para abrirla.
        ("go west", "Gran Salón"),
        ("a 9", "9 step"),
        ("w 6", "Pasillo"),
        ("go north", "closed and locked"),
        ("open door", "unlock the iron door"),
        ("go north", "Biblioteca"),
        // 10. La palanca abre el pasaje secreto (y MAP muestra el plano completo: BONO).
        ("d 7", "7 step"),
        ("w 6", "LEVER"),
        ("interact lever", "hidden passage"),
        ("map", "Sala: Biblioteca"),
        // El segundo goblin protege el pasaje secreto.
        ("a 10", "GOBLIN"),
        ("use sword", "cowers"),
        ("go north", "Cámara del Tesoro"),
        // 11. Intentar abrir el cofre sin la llave.
        ("w 4", "4 step"),
        ("a 2", "CHEST"),
        ("take treasure", "no treasure here"),
        ("open chest", "locked"),
        // 12. Volver a la Biblioteca por la llave dorada.
        ("go south", "Biblioteca"),
        ("s 4", "4 step"),
        ("d 6", "GOLDEN KEY"),
        ("take golden key", "Taken: golden key"),
        ("go north", "Cámara del Tesoro"),
        ("w 4", "4 step"),
        ("a 2", "CHEST"),
        // 13. Abrir el cofre.
        ("open chest", "unlock the chest"),
        // 14. TAKE TREASURE gana el juego.
        ("take treasure", "gather up the treasure"),
    };

    [Fact]
    public void Demo_seed_has_the_expected_layout()
    {
        Dungeon dungeon = Dungeon.CreateBaseDungeon(DemoSeed);
        string RoomOf(string item) => dungeon.Things().Single(t => t.Thing is Item && t.Thing.Matches(item)).Room.Name;

        Assert.Equal(DungeonFactory.RoomNames.Armory, RoomOf("lamp"));
        Assert.Equal(DungeonFactory.RoomNames.Armory, RoomOf("potion"));
        Assert.Equal(DungeonFactory.RoomNames.GreatHall, RoomOf("sword"));
        Assert.Equal(DungeonFactory.RoomNames.Crypt, RoomOf("iron key"));
        Assert.Equal(DungeonFactory.RoomNames.Library, RoomOf("golden key"));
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

    /// <summary>Derrota por el Grue: entrar a las Catacumbas sin luz y hacer cualquier otra cosa que volver.</summary>
    public static readonly string[] GrueDefeat = { "go north", "go west", "go north", "look" };

    /// <summary>Derrota por el goblin: intentar pasar dos veces sin derrotarlo.</summary>
    public static readonly string[] GoblinDefeat = { "go north", "go east", "go east" };

    [Fact]
    public void Defeat_by_the_grue_scenario()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(DemoSeed));
        ActionResult result = ActionResult.Ok(string.Empty);

        foreach (string command in GrueDefeat)
            result = game.ProcessCommand(command);

        Assert.Equal(DungeonFactory.RoomNames.Catacombs, game.Player.CurrentRoom.Name);
        Assert.Contains("eaten by a grue", result.Message);
        Assert.Equal(GameState.Defeated, game.State);
    }

    [Fact]
    public void Defeat_by_the_goblin_scenario()
    {
        var game = new Game(Dungeon.CreateBaseDungeon(DemoSeed));
        var results = GoblinDefeat.Select(game.ProcessCommand).ToList();

        Assert.Contains("WOUNDED", results[^2].Message);
        Assert.Contains("defeated by the goblin", results[^1].Message);
        Assert.Equal(GameState.Defeated, game.State);
    }
}

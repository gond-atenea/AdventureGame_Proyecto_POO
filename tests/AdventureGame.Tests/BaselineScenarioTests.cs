namespace AdventureGame.Tests;

/// <summary>
/// Escenario de demostración de referencia del GDD (sección 9, pasos 1 a 15), el mismo del video demo
/// (ver README.MD). Se juega cuadro por cuadro con la semilla 367:
///   lamp y potion = Armería, sword = Gran Salón, iron key = Cripta (oscura, detrás del primer goblin),
///   golden key = Biblioteca (detrás de la puerta de hierro).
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
        // 3. Movimiento inválido (contra la pared oeste de la Entrada).
        ("west 6", "6 step"),
        ("west", "can't go west"),
        // 2. Moverse por varias salas: Entrada -> pasillo -> Armería.
        ("north", "1 step"),
        ("east 20", "Pasillo"),
        ("east 20", "Armería"),
        ("east 13", "POTION"),
        ("north", "LAMP"),
        // 6. Tomar, ver y soltar objetos.
        ("take lamp", "Taken: lamp"),
        ("take potion", "Taken: potion"),
        ("inventory", "POTION"),
        ("drop potion", "Dropped: potion"),
        ("look", "poción curativa"),
        ("take potion", "Taken: potion"),
        // De regreso: Armería -> pasillo -> Entrada -> pasillo -> Gran Salón.
        ("south", "1 step"),
        ("west 20", "Pasillo"),
        ("west 17", "Entrada"),
        ("west 7", "7 step"),
        ("north 12", "Pasillo"),
        ("north 8", "Gran Salón"),
        ("north 5", "SWORD"),
        ("take sword", "Taken: sword"),
        // 7. El goblin protege la salida a la Cripta: intentar pasar hiere al jugador.
        ("east 10", "GOBLIN"),
        ("south", "WOUNDED"),
        // 8. La poción cura.
        ("use potion", "wounds close"),
        // 9. La espada derrota al goblin (está al lado) y se pasa por su salida.
        ("use sword", "cowers"),
        ("south", "1 step"),
        ("east 3", "Pasillo"),
        ("east 2", "2 step"),
        ("north 2", "2 step"),
        ("east 3", "3 step"),
        // 4. Entrar a una sala oscura sin luz y volver por donde se entró.
        ("east", "completamente oscuro"),
        ("west", "Pasillo"),
        // 5. Encender la lámpara, explorar, apagarla y volver a encenderla.
        ("use lamp", "switch the lamp on"),
        ("east", "Cripta"),
        ("look", "IRON KEY"),
        ("use lamp", "switch the lamp off"),
        ("use lamp", "switch the lamp on"),
        ("south", "IRON KEY"),
        ("take iron key", "Taken: iron key"),
        // Volver al Gran Salón y abrir la puerta de hierro.
        ("north", "1 step"),
        ("west 4", "Pasillo"),
        ("west 3", "3 step"),
        ("south 2", "2 step"),
        ("west 12", "Gran Salón"),
        ("west 9", "9 step"),
        ("north 6", "Pasillo"),
        ("north", "iron door (closed)"),
        ("open door", "unlock the iron door"),
        ("north 3", "Biblioteca"),
        // 10. La palanca abre el pasaje secreto (y MAP muestra el plano completo: BONO).
        ("east 7", "7 step"),
        ("north 6", "LEVER"),
        ("interact lever", "hidden passage"),
        ("map", "Sala: Biblioteca"),
        // El segundo goblin protege el pasaje secreto.
        ("west 10", "GOBLIN"),
        ("use sword", "cowers"),
        ("north 4", "Pasillo"),
        ("north 2", "2 step"),
        ("east 5", "5 step"),
        ("north 3", "Cámara del Tesoro"),
        // 11. Intentar abrir el cofre sin la llave.
        ("north 4", "4 step"),
        ("west 2", "CHEST"),
        ("take treasure", "no treasure here"),
        ("open chest", "locked"),
        // 12. Volver por la llave dorada a la Biblioteca.
        ("east 2", "2 step"),
        ("south 7", "Pasillo"),
        ("south 2", "2 step"),
        ("west 5", "5 step"),
        ("south 6", "Biblioteca"),
        ("south 4", "4 step"),
        ("east 6", "GOLDEN KEY"),
        ("take golden key", "Taken: golden key"),
        ("west 6", "6 step"),
        ("north 7", "Pasillo"),
        ("north 2", "2 step"),
        ("east 5", "5 step"),
        ("north 3", "Cámara del Tesoro"),
        ("north 4", "4 step"),
        ("west 2", "CHEST"),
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
    public static readonly string[] GrueDefeat =
        { "north 20", "north 20", "north 5", "west 20", "west 4", "south", "west 4", "north 4", "west 7", "north 3", "north 2", "look" };

    /// <summary>Derrota por el goblin: intentar pasar dos veces sin derrotarlo.</summary>
    public static readonly string[] GoblinDefeat = { "north 20", "north 20", "north 4", "east 20", "east" };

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

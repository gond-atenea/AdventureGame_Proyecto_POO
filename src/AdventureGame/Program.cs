namespace AdventureGame;

/// <summary>
/// Punto de entrada. Solo se encarga de la consola: leer texto, pasárselo a Game
/// y mostrar el resultado. Toda la lógica vive en Game y en las clases del modelo.
///
/// Uso:
///   dotnet run --project src/AdventureGame                 (objetos en posiciones aleatorias)
///   dotnet run --project src/AdventureGame -- --seed 7     (misma partida cada vez, ideal para el demo)
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        int seed = ParseSeed(args) ?? Random.Shared.Next(1, 100_000);

        Dungeon dungeon = Dungeon.CreateBaseDungeon(seed);
        var game = new Game(dungeon);

        Console.WriteLine($"(Dungeon seed: {seed}. Run with --seed {seed} to replay this exact dungeon.)\n");
        Console.WriteLine(game.Start());
        ShowMap(game);

        while (!game.IsOver)
        {
            Console.Write("\n> ");
            string? input = Console.ReadLine();
            if (input is null)
                break; // Fin de la entrada (Ctrl+D / Ctrl+Z).

            Room roomBefore = game.Player.CurrentRoom;
            ActionResult result = game.ProcessCommand(input);
            Console.WriteLine(result.Message);

            // Mapa automático: se redibuja cada vez que el jugador cambia de sala.
            if (!game.IsOver && game.Player.CurrentRoom != roomBefore)
                ShowMap(game);
        }

        Console.WriteLine();
        Console.WriteLine(game.EndMessage);
        return 0;
    }

    private static void ShowMap(Game game)
    {
        Console.WriteLine();
        Console.WriteLine(game.RenderMap());
    }

    private static int? ParseSeed(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--seed" && int.TryParse(args[i + 1], out int seed))
                return seed;
        }

        return null;
    }
}

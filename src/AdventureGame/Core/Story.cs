namespace AdventureGame;

/// <summary>
/// Textos de la historia: introducción y finales. Están separados de la lógica para poder
/// cambiarlos sin tocar Game.
/// </summary>
public static class Story
{
    public const string Title = "LA MAZMORRA DEL REY ALDRIC";

    public static readonly string[] Intro =
    {
        "Hace cien años, el rey Aldric de Valdoria escondió su tesoro en lo más profundo",
        "de su fortaleza antes de que la ciudad cayera. Nadie que bajó a buscarlo volvió.",
        "",
        "Tú eres Elena, aprendiz de cartógrafa. En la biblioteca del gremio encontraste",
        "un plano antiguo de la mazmorra y una nota escrita a mano por el propio rey:",
        "",
        "   \"Mi tesoro duerme tras la piedra que solo una palanca mueve.",
        "    El oro abre lo que el hierro no puede. Y nunca, nunca,",
        "    camines a oscuras: algo hambriento vive donde no llega la luz.\"",
        "",
        "Al cruzar la reja de la entrada, esta se cierra a tus espaldas con un golpe seco.",
        "Solo hay un camino: encontrar el tesoro del rey Aldric.",
        "",
        "Consejos: busca una lámpara antes de entrar a una sala oscura, y no pases",
        "junto a un goblin sin estar preparada.",
    };

    public const string Victory =
        "Levantas el tesoro del rey Aldric. Bajo las monedas encuentras una llave pequeña\n"
        + "que abre la reja de la entrada. Sales a la luz del día con el oro de Valdoria y un\n"
        + "plano nuevo, dibujado por ti, de la mazmorra que nadie más había vuelto a contar.\n\n"
        + "*** ¡VICTORIA! Encontraste el tesoro del rey Aldric. ***";

    public const string Defeat =
        "La mazmorra guarda un explorador más entre sus muros.\n"
        + "Quizás el próximo cartógrafo encuentre tu plano...\n\n"
        + "*** FIN DEL JUEGO. Has sido derrotada. ***";

    public const string Quit =
        "Decides que ningún tesoro vale tu vida y esperas a que alguien abra la reja.\n"
        + "Adiós, aventurera.";

    /// <summary>La introducción dentro de un marco de texto.</summary>
    public static string FramedIntro()
    {
        int width = Intro.Max(line => line.Length) + 4;
        string border = "+" + new string('=', width) + "+";
        var lines = new List<string>
        {
            border,
            "|" + Center(Title, width) + "|",
            border
        };
        lines.AddRange(Intro.Select(line => "|  " + line.PadRight(width - 2) + "|"));
        lines.Add(border);
        return string.Join("\n", lines);
    }

    private static string Center(string text, int width) =>
        text.PadLeft((width + text.Length) / 2).PadRight(width);
}

namespace AdventureGame;

/// <summary>
/// Convierte el texto del jugador en un <see cref="Command"/>. No distingue mayúsculas.
/// Solo decide si el comando está BIEN FORMADO; no sabe nada del estado del juego
/// (si el objeto existe o si la salida está abierta lo decide Game al ejecutar).
/// </summary>
public sealed class CommandParser
{
    public Command Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Command.Invalid("Please type a command. Type HELP for a list of commands.");

        string[] words = input.Trim().ToUpperInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string verb = words[0];
        string argument = NormalizeArgument(words.Skip(1));

        // W/A/S/D (con un número opcional): caminar cuadro por cuadro. "D 5" = 5 cuadros a la derecha.
        if (TryParseWasd(verb, out Direction step))
            return ParseSteps(step, words.Skip(1).ToArray());

        // "NORTH" por sí solo equivale a "GO NORTH" (pasar a la sala vecina).
        if (verb.Length > 1 && DirectionExtensions.TryParse(verb, out Direction shortcut))
            return ParseGo(shortcut, words.Skip(1).ToArray());

        switch (verb)
        {
            case "GO":
                if (words.Length < 2) return Command.Invalid("Go where? Try GO NORTH.");
                return DirectionExtensions.TryParse(words[1], out Direction direction)
                    ? ParseGo(direction, words.Skip(2).ToArray())
                    : Command.Invalid($"'{words[1].ToLowerInvariant()}' is not a direction. Use NORTH, SOUTH, EAST or WEST.");

            case "WALK":
            case "MOVE":
                if (words.Length < 2) return Command.Invalid("Walk where? Try WALK NORTH 3, or W/A/S/D.");
                return DirectionExtensions.TryParse(words[1], out Direction walkDirection)
                    ? ParseSteps(walkDirection, words.Skip(2).ToArray())
                    : Command.Invalid($"'{words[1].ToLowerInvariant()}' is not a direction. Use NORTH, SOUTH, EAST or WEST.");

            case "LOOK":
            case "L":
                return NoArgument(CommandType.Look, verb, argument);

            case "TAKE":
            case "GET":
            case "GRAB":
                return WithArgument(CommandType.Take, "Take what?", argument);

            case "DROP":
                return WithArgument(CommandType.Drop, "Drop what?", argument);

            case "USE":
                return WithArgument(CommandType.Use, "Use what?", argument);

            case "OPEN":
            case "UNLOCK":
                return WithArgument(CommandType.Open, "Open what?", argument);

            case "INTERACT":
            case "PULL":
            case "PUSH":
                return WithArgument(CommandType.Interact, "Interact with what?", argument);

            case "INVENTORY":
            case "INV":
            case "I":
                return NoArgument(CommandType.Inventory, verb, argument);

            case "MAP":
                return NoArgument(CommandType.Map, verb, argument);

            case "HELP":
            case "?":
                return NoArgument(CommandType.Help, verb, argument);

            case "QUIT":
            case "Q":
            case "EXIT":
                return NoArgument(CommandType.Quit, verb, argument);

            case "N":
            case "E":
                return Command.Invalid("To change rooms write GO NORTH (or GO EAST...). To walk one square use W/A/S/D.");

            default:
                return Command.Invalid($"I don't know the word '{verb.ToLowerInvariant()}'. Type HELP for a list of commands.");
        }
    }

    /// <summary>Máximo de cuadros que se pueden caminar con un solo comando.</summary>
    public const int MaxSteps = 20;

    /// <summary>W = arriba (norte), A = izquierda (oeste), S = abajo (sur), D = derecha (este).</summary>
    private static bool TryParseWasd(string verb, out Direction direction)
    {
        switch (verb)
        {
            case "W": direction = Direction.North; return true;
            case "A": direction = Direction.West; return true;
            case "S": direction = Direction.South; return true;
            case "D": direction = Direction.East; return true;
            default: direction = default; return false;
        }
    }

    /// <summary>GO no lleva número: siempre pasa a la sala vecina.</summary>
    private static Command ParseGo(Direction direction, string[] rest) =>
        rest.Length == 0
            ? Command.Go(direction)
            : Command.Invalid("GO takes you to the next room. To walk several squares use W/A/S/D with a number, like D 5.");

    /// <summary>Lee el número de pasos opcional: "D" = 1 cuadro, "D 5" = 5 cuadros.</summary>
    private static Command ParseSteps(Direction direction, string[] rest)
    {
        if (rest.Length == 0)
            return Command.Step(direction);

        if (rest.Length == 1 && int.TryParse(rest[0], out int steps) && steps is >= 1 and <= MaxSteps)
            return Command.Step(direction, steps);

        return Command.Invalid($"After the direction you can only write a number of steps from 1 to {MaxSteps}, like D 5.");
    }

    private static Command WithArgument(CommandType type, string missingMessage, string argument) =>
        argument.Length == 0 ? Command.Invalid(missingMessage) : Command.Create(type, argument);

    private static Command NoArgument(CommandType type, string verb, string argument) =>
        argument.Length == 0
            ? Command.Create(type)
            : Command.Invalid($"{verb} does not need anything after it.");

    /// <summary>Une las palabras restantes y quita artículos ("TAKE THE LAMP" -> "lamp").</summary>
    private static string NormalizeArgument(IEnumerable<string> words)
    {
        var meaningful = words.Where(w => w is not ("THE" or "A" or "AN"));
        return string.Join(' ', meaningful).ToLowerInvariant();
    }
}

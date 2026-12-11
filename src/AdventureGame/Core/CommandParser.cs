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

        // Atajo: "NORTH" o "N" por sí solo equivale a "GO NORTH".
        if (words.Length == 1 && DirectionExtensions.TryParse(verb, out Direction shortcut))
            return Command.Go(shortcut);

        switch (verb)
        {
            case "GO":
            case "MOVE":
            case "WALK":
                if (argument.Length == 0) return Command.Invalid("Go where? Try GO NORTH.");
                return DirectionExtensions.TryParse(argument, out Direction direction)
                    ? Command.Go(direction)
                    : Command.Invalid($"'{argument.ToLowerInvariant()}' is not a direction. Use NORTH, SOUTH, EAST or WEST.");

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

            default:
                return Command.Invalid($"I don't know the word '{verb.ToLowerInvariant()}'. Type HELP for a list of commands.");
        }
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

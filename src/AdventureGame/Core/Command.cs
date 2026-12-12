namespace AdventureGame;

/// <summary>
/// Un comando ya interpretado: su tipo y su argumento (por ejemplo GO + NORTH, TAKE + LAMP).
/// Un comando con Type = Unknown es INVÁLIDO: el juego no lo reconoce como acción.
/// </summary>
public sealed class Command
{
    public CommandType Type { get; }

    /// <summary>Objeto mencionado ("lamp", "iron key"). Vacío si el comando no lleva objeto.</summary>
    public string Argument { get; }

    /// <summary>Solo tiene sentido cuando Type == Go.</summary>
    public Direction Direction { get; }

    /// <summary>Cuántos cuadros avanzar (GO NORTH 5). Solo tiene sentido cuando Type == Go.</summary>
    public int Steps { get; }

    /// <summary>Explica por qué el comando es inválido. Vacío si es válido.</summary>
    public string ErrorMessage { get; }

    public bool IsValid => Type != CommandType.Unknown;

    private Command(CommandType type, string argument, Direction direction, int steps, string errorMessage)
    {
        Type = type;
        Argument = argument;
        Direction = direction;
        Steps = steps;
        ErrorMessage = errorMessage;
    }

    public static Command Create(CommandType type, string argument = "") =>
        new(type, argument, default, 0, string.Empty);

    public static Command Go(Direction direction, int steps = 1) =>
        new(CommandType.Go, direction.ToText(), direction, steps, string.Empty);

    public static Command Invalid(string errorMessage) =>
        new(CommandType.Unknown, string.Empty, default, 0, errorMessage);

    public override string ToString() =>
        IsValid ? $"{Type} {Argument}".Trim() : $"Invalid ({ErrorMessage})";
}

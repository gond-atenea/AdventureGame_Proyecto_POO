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

    /// <summary>Explica por qué el comando es inválido. Vacío si es válido.</summary>
    public string ErrorMessage { get; }

    public bool IsValid => Type != CommandType.Unknown;

    private Command(CommandType type, string argument, Direction direction, string errorMessage)
    {
        Type = type;
        Argument = argument;
        Direction = direction;
        ErrorMessage = errorMessage;
    }

    public static Command Create(CommandType type, string argument = "") =>
        new(type, argument, default, string.Empty);

    public static Command Go(Direction direction) =>
        new(CommandType.Go, direction.ToText(), direction, string.Empty);

    public static Command Invalid(string errorMessage) =>
        new(CommandType.Unknown, string.Empty, default, errorMessage);

    public override string ToString() =>
        IsValid ? $"{Type} {Argument}".Trim() : $"Invalid ({ErrorMessage})";
}

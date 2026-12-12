namespace AdventureGame;

/// <summary>Direcciones válidas de una salida.</summary>
public enum Direction
{
    North,
    South,
    East,
    West
}

public static class DirectionExtensions
{
    /// <summary>Convierte texto como "N" o "north" en una Direction (sin distinguir mayúsculas).</summary>
    public static bool TryParse(string? text, out Direction direction)
    {
        switch (text?.Trim().ToUpperInvariant())
        {
            case "N": case "NORTH": direction = Direction.North; return true;
            case "S": case "SOUTH": direction = Direction.South; return true;
            case "E": case "EAST": direction = Direction.East; return true;
            case "W": case "WEST": direction = Direction.West; return true;
            default: direction = default; return false;
        }
    }

    public static Direction Opposite(this Direction direction) => direction switch
    {
        Direction.North => Direction.South,
        Direction.South => Direction.North,
        Direction.East => Direction.West,
        Direction.West => Direction.East,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public static string ToText(this Direction direction) => direction.ToString().ToLowerInvariant();

    /// <summary>Nombre en español para las descripciones ("north" -> "norte").</summary>
    public static string ToSpanish(this Direction direction) => direction switch
    {
        Direction.North => "norte",
        Direction.South => "sur",
        Direction.East => "este",
        Direction.West => "oeste",
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}

namespace AdventureGame;

/// <summary>
/// Conecta una habitación con otra en una dirección.
/// Puede estar oculta (IsEnabled = false, se habilita con la palanca) o tener una puerta.
/// </summary>
public sealed class Exit
{
    public Exit(Direction direction, Room destination, Door? door = null, bool isEnabled = true)
    {
        Direction = direction;
        Destination = destination;
        Door = door;
        IsEnabled = isEnabled;
    }

    public Direction Direction { get; }

    public Room Destination { get; }

    public Door? Door { get; }

    /// <summary>False mientras el pasaje esté oculto.</summary>
    public bool IsEnabled { get; private set; }

    public bool CanTraverse() => IsEnabled && (Door is null || Door.IsOpen);

    /// <summary>Revela un pasaje oculto.</summary>
    public void OpenPassage() => IsEnabled = true;
}

namespace AdventureGame;

/// <summary>
/// El jugador: salud, ubicación e inventario.
/// ENCAPSULACIÓN: los setters son privados; otras clases solo pueden cambiar
/// su estado a través de operaciones válidas (MoveTo, Wound, Heal, Die...).
/// </summary>
public sealed class Player
{
    private readonly HashSet<Room> _visitedRooms = new();
    private readonly HashSet<Room> _seenRooms = new();

    public Player(Room startRoom)
    {
        CurrentRoom = startRoom;
        _visitedRooms.Add(startRoom);
        LookAround();
    }

    public HealthState Condition { get; private set; } = HealthState.Healthy;

    public bool IsAlive { get; private set; } = true;

    public Room CurrentRoom { get; private set; }

    /// <summary>Sala de la que vino el jugador. Volver a ella es seguro en la oscuridad.</summary>
    public Room? PreviousRoom { get; private set; }

    public Inventory Inventory { get; } = new();

    public IReadOnlyCollection<Room> VisitedRooms => _visitedRooms;

    public bool HasVisited(Room room) => _visitedRooms.Contains(room);

    /// <summary>Salas que el jugador ha visto CON LUZ: solo de esas conoce el contenido (para el mapa).</summary>
    public bool HasSeen(Room room) => _seenRooms.Contains(room);

    /// <summary>Si la sala actual está iluminada, el jugador ve (y recuerda) lo que hay en ella.</summary>
    public void LookAround()
    {
        if (CurrentRoom.IsIlluminatedFor(this))
            _seenRooms.Add(CurrentRoom);
    }

    public void MoveTo(Room destination)
    {
        PreviousRoom = CurrentRoom;
        CurrentRoom = destination;
        _visitedRooms.Add(destination);
    }

    public void Wound() => Condition = HealthState.Wounded;

    public void Heal() => Condition = HealthState.Healthy;

    public void Die() => IsAlive = false;

    /// <summary>Mueve el objeto de la sala actual al inventario.</summary>
    public bool TakeItem(Item item)
    {
        if (!CurrentRoom.RemoveItem(item))
            return false;

        Inventory.Add(item);
        item.OnTaken(this);
        return true;
    }

    /// <summary>Mueve el objeto del inventario a la sala actual.</summary>
    public bool DropItem(Item item)
    {
        if (!Inventory.Remove(item))
            return false;

        CurrentRoom.AddItem(item);
        return true;
    }

    public bool HasActiveLight() => Inventory.HasActiveLight();
}

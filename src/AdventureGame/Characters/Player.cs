namespace AdventureGame;

/// <summary>
/// El jugador: salud, posición en el plano, sala actual e inventario.
/// ENCAPSULACIÓN: los setters son privados; otras clases solo pueden cambiar
/// su estado a través de operaciones válidas (StepTo, Wound, Heal, Die, TakeItem...).
/// </summary>
public sealed class Player
{
    private readonly Dungeon _dungeon;
    private readonly HashSet<Room> _visitedRooms = new();
    private readonly HashSet<Room> _seenRooms = new();
    private readonly List<Tile> _trail = new();

    public Player(Dungeon dungeon)
    {
        _dungeon = dungeon;
        Position = dungeon.StartTile;
        CurrentRoom = dungeon.RoomAt(Position) ?? dungeon.StartRoom;
        _visitedRooms.Add(CurrentRoom);
        LookAround();
    }

    public HealthState Condition { get; private set; } = HealthState.Healthy;

    public bool IsAlive { get; private set; } = true;

    /// <summary>Cuadro del plano donde está el jugador.</summary>
    public Tile Position { get; private set; }

    /// <summary>Sala o pasillo que contiene la posición del jugador.</summary>
    public Room CurrentRoom { get; private set; }

    /// <summary>Sala o pasillo de donde vino al entrar a la sala actual.</summary>
    public Room? PreviousRoom { get; private set; }

    /// <summary>
    /// Cuadros recorridos desde que entró a la sala actual, empezando por el cuadro de afuera.
    /// Volver sobre este camino es "regresar por la salida por la que entró" (regla de oscuridad).
    /// </summary>
    public IReadOnlyList<Tile> Trail => _trail;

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

    /// <summary>¿Este paso es volver sobre el camino por el que entró a la sala actual?</summary>
    public bool IsStepBack(Tile next) => _trail.Count > 0 && _trail[^1] == next;

    /// <summary>Avanza un cuadro. <paramref name="area"/> es la sala o pasillo de ese cuadro.</summary>
    public void StepTo(Tile next, Room area)
    {
        if (area != CurrentRoom)
        {
            PreviousRoom = CurrentRoom;
            _trail.Clear();
            _trail.Add(Position);
            CurrentRoom = area;
            _visitedRooms.Add(area);
        }
        else if (IsStepBack(next))
        {
            _trail.RemoveAt(_trail.Count - 1);
        }
        else
        {
            _trail.Add(Position);
        }

        Position = next;
    }

    /// <summary>
    /// GO: pasa directamente a otra sala y aparece en <paramref name="arrival"/>, la entrada de esa sala.
    /// <paramref name="doorway"/> es el cuadro de afuera por el que se entra (para poder volver a pie).
    /// </summary>
    public void JumpTo(Room room, Tile arrival, Tile doorway, Room? corridor)
    {
        PreviousRoom = CurrentRoom;
        _trail.Clear();
        _trail.Add(doorway);
        CurrentRoom = room;
        Position = arrival;
        _visitedRooms.Add(room);
        if (corridor is not null)
            _visitedRooms.Add(corridor);
    }

    /// <summary>Objetos, objetos fijos y criaturas al lado del jugador (en cruz) o en su mismo cuadro.</summary>
    public IEnumerable<GameObject> ThingsInReach() => _dungeon.ThingsNear(Position);

    public IEnumerable<Creature> CreaturesInReach() => ThingsInReach().OfType<Creature>();

    public void Wound() => Condition = HealthState.Wounded;

    public void Heal() => Condition = HealthState.Healthy;

    public void Die() => IsAlive = false;

    /// <summary>Mueve el objeto del suelo al inventario. El objeto debe estar al alcance.</summary>
    public bool TakeItem(Item item)
    {
        Room? area = _dungeon.AreaOf(item);
        if (area is null || item.Position is not { } p || !p.IsNextTo(Position) || !area.RemoveItem(item))
            return false;

        item.Position = null;
        Inventory.Add(item);
        item.OnTaken(this);
        return true;
    }

    /// <summary>Deja el objeto del inventario en el cuadro del jugador.</summary>
    public bool DropItem(Item item)
    {
        if (!Inventory.Remove(item))
            return false;

        CurrentRoom.AddItem(item, Position);
        return true;
    }

    public bool HasActiveLight() => Inventory.HasActiveLight();
}

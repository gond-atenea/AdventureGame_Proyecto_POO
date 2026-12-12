using System.Text;

namespace AdventureGame;

/// <summary>
/// Una zona del plano: una sala con nombre (Gran Salón, Cripta...) o un pasillo entre salas.
/// Guarda sus objetos, objetos fijos y criaturas, cada uno en su cuadro (Position), y sus salidas
/// hacia otras salas. Decide qué ve el jugador (Describe) y si está iluminada (IsIlluminatedFor).
/// </summary>
public sealed class Room
{
    private readonly List<Item> _items = new();
    private readonly List<InteractiveObject> _objects = new();
    private readonly List<Creature> _creatures = new();
    private readonly Dictionary<Direction, Exit> _exits = new();
    private readonly HashSet<Tile> _corridorTiles = new();

    public Room(string name, string description, bool isDark = false)
    {
        Name = name;
        Description = description;
        IsDark = isDark;
    }

    public string Name { get; }

    public string Description { get; }

    /// <summary>True si la sala NO tiene luz propia.</summary>
    public bool IsDark { get; }

    /// <summary>Zona rectangular del plano que ocupa una sala con nombre.</summary>
    public TileRect? Area { get; init; }

    /// <summary>True si es un pasillo creado a partir del plano (no una sala con nombre).</summary>
    public bool IsCorridor { get; private init; }

    /// <summary>En un pasillo: la salida del juego que representa (null si es un túnel sin salida).</summary>
    public Exit? CorridorExit { get; private init; }

    /// <summary>Crea un pasillo con sus cuadros. Lo usa Dungeon al leer el plano.</summary>
    internal static Room CreateCorridor(IEnumerable<Tile> tiles, Exit? exit)
    {
        var corridor = new Room("Pasillo", "Un pasillo estrecho de piedra. Tus pasos resuenan entre los muros.")
        {
            IsCorridor = true,
            CorridorExit = exit
        };
        corridor._corridorTiles.UnionWith(tiles);
        return corridor;
    }

    /// <summary>Un pasillo oculto (su salida aún no está habilitada) se comporta como pared.</summary>
    public bool IsHiddenPassage => IsCorridor && CorridorExit is { IsEnabled: false };

    /// <summary>Cuadros que ocupa (para una sala, todos los de su rectángulo, incluidas columnas y muros internos).</summary>
    public IEnumerable<Tile> Tiles => IsCorridor ? _corridorTiles : Area?.Tiles ?? Enumerable.Empty<Tile>();

    public bool ContainsTile(Tile tile) => IsCorridor ? _corridorTiles.Contains(tile) : Area?.Contains(tile) == true;

    public IReadOnlyList<Item> Items => _items;

    public IReadOnlyList<InteractiveObject> Objects => _objects;

    public IReadOnlyList<Creature> Creatures => _creatures;

    /// <summary>Salidas que el jugador conoce (las ocultas no aparecen).</summary>
    public IEnumerable<Exit> VisibleExits => _exits.Values.Where(e => e.IsEnabled).OrderBy(e => e.Direction);

    /// <summary>Todas las salidas, incluidas las ocultas (para el mapa y las pruebas).</summary>
    internal IEnumerable<Exit> AllExits => _exits.Values;

    /// <summary>Cuadro por defecto para lo que se agrega sin indicar cuadro: el centro de la sala.</summary>
    private Tile? DefaultTile => Area?.Center ?? (IsCorridor ? _corridorTiles.First() : null);

    /// <summary>
    /// Pone un objeto en la sala, en el cuadro indicado. Sin cuadro, conserva el suyo o queda en el centro.
    /// </summary>
    public void AddItem(Item item, Tile? at = null)
    {
        item.Position = at ?? item.Position ?? DefaultTile;
        if (!_items.Contains(item))
            _items.Add(item);
    }

    public bool RemoveItem(Item item) => _items.Remove(item);

    public void AddObject(InteractiveObject obj, Tile? at = null)
    {
        obj.Position = at ?? obj.Position ?? DefaultTile;
        if (!_objects.Contains(obj))
            _objects.Add(obj);
    }

    public void AddCreature(Creature creature, Tile? at = null)
    {
        if (at is not null)
            creature.Position = at;
        _creatures.Add(creature);
    }

    public void AddExit(Exit exit) => _exits[exit.Direction] = exit;

    public Item? FindItem(string text) => _items.FirstOrDefault(i => i.Matches(text));

    public InteractiveObject? FindObject(string text) => _objects.FirstOrDefault(o => o.Matches(text));

    /// <summary>Devuelve la salida en esa dirección, o null si no existe o sigue oculta.</summary>
    public Exit? GetExit(Direction direction) =>
        _exits.TryGetValue(direction, out Exit? exit) && exit.IsEnabled ? exit : null;

    /// <summary>¿Hay en el suelo de esta sala una fuente de luz encendida?</summary>
    public bool HasLightSourceOnFloor() =>
        _items.OfType<ILightSource>().Any(light => light.IsProvidingLight());

    /// <summary>
    /// Una sala está iluminada si:
    ///   1) no es oscura, o
    ///   2) el jugador lleva una luz encendida, o
    ///   3) hay una luz encendida en el suelo de la sala (corrección del profesor:
    ///      una lámpara encendida que se suelta SIGUE iluminando la sala donde quedó).
    /// </summary>
    public bool IsIlluminatedFor(Player player) =>
        !IsDark || player.HasActiveLight() || HasLightSourceOnFloor();

    public string Describe(Player player)
    {
        if (!IsIlluminatedFor(player))
        {
            return $"== {Name} ==\nEstá completamente oscuro. Es probable que te devore un grue.\n"
                 + "(Aquí solo es seguro volver por donde viniste o encender una lámpara que lleves.)";
        }

        var text = new StringBuilder();
        text.AppendLine($"== {Name} ==");
        text.AppendLine(Wrap(Description, 80));

        if (_items.Count > 0)
            text.AppendLine("Ves: " + string.Join(", ", _items.Select(i => i.Describe())) + ".");

        foreach (InteractiveObject obj in _objects)
            text.AppendLine(obj.Describe());

        // Una puerta está en su pasillo, pero también se menciona en las salas que conecta.
        if (!IsCorridor)
        {
            foreach (Door door in VisibleExits.Select(e => e.Door).OfType<Door>().Distinct())
                text.AppendLine(door.Describe());
        }

        foreach (Creature creature in _creatures.Where(c => c.IsVisible))
            text.AppendLine(creature.Describe());

        if (!IsCorridor)
        {
            List<string> exits = VisibleExits
                .Select(e => $"{e.Direction.ToSpanish()} ({e.Direction.ToText().ToUpperInvariant()})")
                .ToList();
            text.AppendLine(exits.Count == 0 ? "No hay salidas." : "Salidas: " + string.Join(", ", exits) + ".");
        }

        List<string> inReach = player.ThingsInReach().Select(o => o.Name.ToUpperInvariant()).ToList();
        text.Append(inReach.Count == 0
            ? "No hay nada a tu alcance: acércate a algo para tomarlo o usarlo."
            : "A tu alcance: " + string.Join(", ", inReach) + ".");

        return text.ToString().TrimEnd();
    }

    /// <summary>Corta un texto largo en líneas de como máximo <paramref name="width"/> caracteres.</summary>
    private static string Wrap(string text, int width)
    {
        var lines = new List<string>();
        var line = new StringBuilder();
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > width)
            {
                lines.Add(line.ToString());
                line.Clear();
            }
            if (line.Length > 0) line.Append(' ');
            line.Append(word);
        }
        lines.Add(line.ToString());
        return string.Join("\n", lines);
    }

    public override string ToString() => Name;
}

using System.Text;

namespace AdventureGame;

/// <summary>
/// Una habitación con sus objetos, objetos fijos, criaturas y salidas.
/// Decide qué ve el jugador (Describe) y si está iluminada (IsIlluminatedFor).
/// </summary>
public sealed class Room
{
    private readonly List<Item> _items = new();
    private readonly List<InteractiveObject> _objects = new();
    private readonly List<Creature> _creatures = new();
    private readonly Dictionary<Direction, Exit> _exits = new();

    public Room(string name, string description, bool isDark = false, int mapX = 0, int mapY = 0)
    {
        Name = name;
        Description = description;
        IsDark = isDark;
        MapX = mapX;
        MapY = mapY;
    }

    public string Name { get; }

    public string Description { get; }

    /// <summary>True si la sala NO tiene luz propia.</summary>
    public bool IsDark { get; }

    /// <summary>Posición en la cuadrícula del calabozo (para el comando MAP).</summary>
    public int MapX { get; }

    public int MapY { get; }

    /// <summary>Zona del plano (TileMap) que ocupa esta sala. null si el calabozo no tiene plano.</summary>
    public TileRect? Area { get; init; }

    public IReadOnlyList<Item> Items => _items;

    public IReadOnlyList<InteractiveObject> Objects => _objects;

    public IReadOnlyList<Creature> Creatures => _creatures;

    /// <summary>Salidas que el jugador conoce (las ocultas no aparecen).</summary>
    public IEnumerable<Exit> VisibleExits => _exits.Values.Where(e => e.IsEnabled).OrderBy(e => e.Direction);

    /// <summary>Todas las salidas, incluidas las ocultas (para el mapa y las pruebas).</summary>
    internal IEnumerable<Exit> AllExits => _exits.Values;

    public void AddItem(Item item)
    {
        if (!_items.Contains(item))
            _items.Add(item);
    }

    public bool RemoveItem(Item item) => _items.Remove(item);

    public void AddObject(InteractiveObject obj) => _objects.Add(obj);

    public void AddCreature(Creature creature) => _creatures.Add(creature);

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

        foreach (Creature creature in _creatures.Where(c => c.IsVisible))
            text.AppendLine(creature.Describe());

        List<string> exits = VisibleExits
            .Select(e => $"{e.Direction.ToSpanish()} ({e.Direction.ToText().ToUpperInvariant()})")
            .ToList();
        text.Append(exits.Count == 0 ? "No hay salidas." : "Salidas: " + string.Join(", ", exits) + ".");

        return text.ToString();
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

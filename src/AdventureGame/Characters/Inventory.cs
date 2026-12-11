namespace AdventureGame;

/// <summary>
/// Objetos que lleva el jugador. Está separado de los objetos de cada sala:
/// un objeto está en el inventario O en una sala, nunca en los dos.
/// </summary>
public sealed class Inventory
{
    private readonly List<Item> _items = new();

    public IReadOnlyList<Item> Items => _items;

    public bool IsEmpty => _items.Count == 0;

    public void Add(Item item)
    {
        if (!_items.Contains(item))
            _items.Add(item);
    }

    public bool Remove(Item item) => _items.Remove(item);

    public bool Contains(Item item) => _items.Contains(item);

    public Item? FindByName(string text) => _items.FirstOrDefault(i => i.Matches(text));

    /// <summary>Busca una llave que abra el objeto bloqueable.</summary>
    public Key? FindKeyFor(LockableObject lockable) =>
        _items.OfType<Key>().FirstOrDefault(k => k.Unlocks(lockable));

    /// <summary>¿Llevo alguna fuente de luz encendida?</summary>
    public bool HasActiveLight() =>
        _items.OfType<ILightSource>().Any(light => light.IsProvidingLight());

    public string Describe()
    {
        if (IsEmpty)
            return "You are carrying nothing.";

        return "You are carrying:\n" + string.Join("\n", _items.Select(i => "  - " + i.Describe()));
    }
}

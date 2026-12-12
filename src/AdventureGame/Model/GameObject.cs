namespace AdventureGame;

/// <summary>
/// Raíz abstracta de todo lo que existe dentro de una habitación:
/// objetos recogibles, objetos fijos y criaturas.
/// </summary>
public abstract class GameObject
{
    private readonly string[] _aliases;

    protected GameObject(string name, string description, params string[] aliases)
    {
        Name = name;
        Description = description;
        _aliases = aliases;
    }

    public string Name { get; }

    public string Description { get; }

    /// <summary>Cuadro del plano donde está. null mientras no está en el suelo (por ejemplo, en el inventario).</summary>
    public Tile? Position { get; internal set; }

    /// <summary>¿El texto escrito por el jugador se refiere a este objeto? ("lamp", "brass lamp"...)</summary>
    public bool Matches(string text)
    {
        string wanted = text.Trim();
        return string.Equals(Name, wanted, StringComparison.OrdinalIgnoreCase)
            || _aliases.Any(a => string.Equals(a, wanted, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Descripción corta del estado actual. Cada subclase decide cómo describirse.</summary>
    public abstract string Describe();

    /// <summary>
    /// Símbolo con el que aparece en el mapa (polimorfismo: cada clase elige el suyo).
    /// null = no se dibuja dentro de la sala (por ejemplo el Grue, o la puerta, que se dibuja en el pasillo).
    /// </summary>
    public virtual char? MapSymbol => null;

    /// <summary>Versión de 2 caracteres para el plano (por ejemplo "SW" = sword, "GO" = goblin).</summary>
    public virtual string? MapTile => MapSymbol is char c ? c + " " : null;

    /// <summary>Agrega la palabra en inglés que el jugador debe escribir: "una espada (SWORD)".</summary>
    protected string WithKeyword(string phrase) => $"{phrase} ({Name.ToUpperInvariant()})";

    public override string ToString() => Name;
}

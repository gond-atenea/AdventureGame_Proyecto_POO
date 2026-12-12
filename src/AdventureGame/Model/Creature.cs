namespace AdventureGame;

/// <summary>
/// Base abstracta de las criaturas. Game llama a estos métodos SIN saber qué criatura es
/// (polimorfismo): cada subclase sobrescribe solo las reacciones que le importan.
/// Devolver null significa "esta criatura no reacciona".
/// </summary>
public abstract class Creature : GameObject
{
    protected Creature(string name, string description, params string[] aliases)
        : base(name, description, aliases)
    {
    }

    public bool IsActive { get; protected set; } = true;

    /// <summary>¿Se ve en la descripción de la sala? El Grue, por ejemplo, nunca se ve.</summary>
    public virtual bool IsVisible => true;

    /// <summary>El jugador intenta pasar a otra sala con GO por <paramref name="exit"/>.</summary>
    public virtual ActionResult? ReactToExitAttempt(Exit exit, Player player) => null;

    /// <summary>
    /// El jugador intenta pisar el cuadro de esta criatura. null = no reacciona.
    /// Una criatura activa que reacciona impide el paso.
    /// </summary>
    public virtual ActionResult? ReactToApproach(Player player) => null;

    /// <summary>El jugador hizo una acción insegura en una sala oscura.</summary>
    public virtual ActionResult? ReactToUnsafeAction(Player player) => null;

    /// <summary>El jugador usó un arma estando al lado de esta criatura.</summary>
    public virtual ActionResult? ReactToWeapon(Player player) => null;
}

namespace AdventureGame;

/// <summary>Base abstracta de los objetos que el jugador puede recoger (TAKE) y soltar (DROP).</summary>
public abstract class Item : GameObject
{
    protected Item(string name, string description, params string[] aliases)
        : base(name, description, aliases)
    {
    }

    /// <summary>Se ejecuta justo después de que el jugador recoge el objeto. Por defecto no hace nada.</summary>
    public virtual void OnTaken(Player player)
    {
    }
}

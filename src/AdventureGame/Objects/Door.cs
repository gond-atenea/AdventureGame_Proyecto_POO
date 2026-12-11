namespace AdventureGame;

/// <summary>Puerta entre dos habitaciones. Mientras esté cerrada, la salida no se puede cruzar.</summary>
public sealed class Door : LockableObject
{
    public Door(string name, string description, string requiredKeyId, bool startsLocked, params string[] aliases)
        : base(name, description, requiredKeyId, startsLocked, aliases)
    {
    }

    protected override string OnOpened(Player player) => $"The {Name} creaks open.";

    public override string Describe()
    {
        string state = IsOpen ? "open" : IsLocked ? "closed and locked" : "closed";
        return $"There is {WithArticle(Name)} here ({state}).";
    }
}

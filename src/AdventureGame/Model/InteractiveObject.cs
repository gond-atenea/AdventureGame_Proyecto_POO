namespace AdventureGame;

/// <summary>Base abstracta de los objetos fijos de una habitación: no se pueden recoger.</summary>
public abstract class InteractiveObject : GameObject
{
    protected InteractiveObject(string name, string description, params string[] aliases)
        : base(name, description, aliases)
    {
    }
}

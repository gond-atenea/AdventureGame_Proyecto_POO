namespace AdventureGame;

/// <summary>
/// Comportamiento común de abrir y bloquear para Door y TreasureChest.
/// Open() es un MÉTODO PLANTILLA: define los pasos fijos (¿ya abierto? ¿bloqueado? ¿hay llave?)
/// y deja a cada subclase el paso variable OnOpened().
/// </summary>
public abstract class LockableObject : InteractiveObject, IOpenable
{
    protected LockableObject(string name, string description, string requiredKeyId, bool startsLocked,
        params string[] aliases)
        : base(name, description, aliases)
    {
        RequiredKeyId = requiredKeyId;
        IsLocked = startsLocked;
    }

    public string RequiredKeyId { get; }

    public bool IsLocked { get; private set; }

    public bool IsOpen { get; private set; }

    public ActionResult Open(Player player)
    {
        if (IsOpen)
            return ActionResult.Fail($"The {Name} is already open.");

        string unlockText = string.Empty;
        if (IsLocked)
        {
            Key? key = player.Inventory.FindKeyFor(this);
            if (key is null)
                return ActionResult.Fail($"The {Name} is locked. You need the right key.");

            IsLocked = false; // La llave NO se consume.
            unlockText = $"You unlock the {Name} with the {key.Name}. ";
        }

        IsOpen = true;
        return ActionResult.Ok(unlockText + OnOpened(player));
    }

    /// <summary>Lo que pasa justo después de abrirse. Cada subclase lo define.</summary>
    protected abstract string OnOpened(Player player);
}

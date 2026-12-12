namespace AdventureGame;

/// <summary>Palanca: al accionarla (INTERACT LEVER) habilita un pasaje oculto. Solo funciona una vez.</summary>
public sealed class Lever : InteractiveObject, IInteractable
{
    private readonly Exit[] _targetExits;

    /// <param name="targetExits">Las salidas ocultas que revela (normalmente ida y vuelta).</param>
    public Lever(params Exit[] targetExits)
        : base("lever", "A rusty iron lever set into the wall.", "rusty lever", "iron lever")
    {
        _targetExits = targetExits;
    }

    public bool IsActivated { get; private set; }

    public ActionResult Interact(Player player)
    {
        if (IsActivated)
            return ActionResult.Fail("The lever has already been pulled. It won't move any further.");

        IsActivated = true;
        foreach (Exit exit in _targetExits)
            exit.OpenPassage();

        string direction = _targetExits.Length > 0 ? _targetExits[0].Direction.ToText() : "somewhere";
        return ActionResult.Ok($"You pull the lever. With a grinding sound, a hidden passage opens to the {direction}!");
    }

    public override string Describe() => IsActivated
        ? $"{WithKeyword("La palanca oxidada")} ya está bajada."
        : $"{WithKeyword("Una palanca oxidada")} sobresale de la pared.";

    public override char? MapSymbol => IsActivated ? 'v' : 'V';

    public override string? MapTile => IsActivated ? "lv" : "LV";
}

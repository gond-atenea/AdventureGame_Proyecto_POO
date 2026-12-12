namespace AdventureGame;

/// <summary>
/// Cofre: guarda el tesoro hasta que se abre. Antes de abrirse el tesoro NO está en la sala,
/// por eso TAKE TREASURE se rechaza. Al abrirse, OnOpened coloca el tesoro en la sala.
/// </summary>
public sealed class TreasureChest : LockableObject
{
    private Treasure? _treasure;

    public TreasureChest(Treasure treasure, string requiredKeyId)
        : base("chest", "A heavy wooden chest bound with gold.", requiredKeyId, startsLocked: true,
            "treasure chest", "box")
    {
        _treasure = treasure;
    }

    public bool ContainsTreasure => _treasure is not null;

    protected override string OnOpened(Player player)
    {
        if (_treasure is null)
            return "The chest is empty.";

        player.CurrentRoom.AddItem(_treasure, player.Position); // El tesoro cae a los pies del jugador.
        _treasure = null;
        return "The lid swings open. Gold and jewels spill out at your feet: the treasure lies before you!";
    }

    public override string Describe()
    {
        string state = IsOpen ? "abierto" : IsLocked ? "cerrado con llave" : "cerrado";
        return $"Hay {WithKeyword("un cofre del tesoro")}: está {state}.";
    }

    public override char? MapSymbol => 'C';

    public override string? MapTile => "CH";
}

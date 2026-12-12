namespace AdventureGame;

/// <summary>El tesoro. Recogerlo (TAKE TREASURE) gana el juego.</summary>
public sealed class Treasure : Item
{
    public Treasure()
        : base("treasure", "A pile of gold coins and jewels.", "gold", "jewels")
    {
    }

    public bool IsCollected { get; private set; }

    public override void OnTaken(Player player) => IsCollected = true;

    public override string Describe() => WithKeyword("el resplandeciente tesoro del rey Aldric");

    public override char? MapSymbol => '$';

    public override string? MapTile => "$$";
}

namespace AdventureGame;

/// <summary>
/// Arma: al usarla, pregunta a cada criatura que está al lado del jugador (en cruz) cómo reacciona
/// (polimorfismo). Solo el Goblin activo reacciona; las demás criaturas devuelven null.
/// </summary>
public sealed class Weapon : Item, IUsable
{
    public Weapon()
        : base("sword", "A short, sharp sword.", "short sword", "weapon", "blade")
    {
    }

    public ActionResult Use(Player player)
    {
        foreach (Creature creature in player.CreaturesInReach())
        {
            ActionResult? reaction = creature.ReactToWeapon(player);
            if (reaction is not null)
                return reaction;
        }

        return ActionResult.Fail("You swing the sword at the empty air. Nothing happens: there is no enemy next to you.");
    }

    public override string Describe() => WithKeyword("una espada corta");

    public override char? MapSymbol => 'S';

    public override string? MapTile => "SW";
}

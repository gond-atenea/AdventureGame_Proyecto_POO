namespace AdventureGame;

/// <summary>
/// Arma: al usarla, pregunta a cada criatura de la sala cómo reacciona (polimorfismo).
/// Solo el Goblin activo reacciona; las demás criaturas devuelven null.
/// </summary>
public sealed class Weapon : Item, IUsable
{
    public Weapon()
        : base("sword", "A short, sharp sword.", "short sword", "weapon", "blade")
    {
    }

    public ActionResult Use(Player player)
    {
        foreach (Creature creature in player.CurrentRoom.Creatures)
        {
            ActionResult? reaction = creature.ReactToWeapon(player);
            if (reaction is not null)
                return reaction;
        }

        return ActionResult.Fail("You swing the sword at the empty air. There is nothing to fight here.");
    }

    public override string Describe() => WithKeyword("una espada corta");

    public override char? MapSymbol => 'S';

    public override string? MapTile => "SW";
}

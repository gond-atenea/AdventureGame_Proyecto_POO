namespace AdventureGame;

/// <summary>Poción: cura al jugador herido y se consume. Si el jugador está sano, no se gasta.</summary>
public sealed class Potion : Item, IUsable
{
    public Potion()
        : base("potion", "A small vial of red healing potion.", "healing potion", "vial")
    {
    }

    public ActionResult Use(Player player)
    {
        if (player.Condition == HealthState.Healthy)
            return ActionResult.Fail("You are not hurt. Better save the potion for later.");

        player.Heal();
        player.Inventory.Remove(this); // Se consume.
        return ActionResult.Ok("You drink the potion. Your wounds close and you feel healthy again.");
    }

    public override string Describe() => WithKeyword("una poción curativa");

    public override char? MapSymbol => 'P';

    public override string? MapTile => "PO";
}

namespace AdventureGame;

/// <summary>
/// Goblin: se para en la entrada de una salida y la protege. Si el jugador sano intenta pasar
/// (pisar su cuadro), queda herido y no pasa. Si el jugador ya está herido, el goblin lo derrota.
/// Usar el arma estando a su lado (en cruz) lo deja inactivo: ya no bloquea ni hace daño.
/// </summary>
public sealed class Goblin : Creature
{
    private readonly Exit _guardedExit;

    public Goblin(Exit guardedExit)
        : base("goblin", "A snarling goblin with a rusty dagger.")
    {
        _guardedExit = guardedExit;
    }

    /// <summary>GO por la salida que protege (AGB-FR-020).</summary>
    public override ActionResult? ReactToExitAttempt(Exit exit, Player player) =>
        exit == _guardedExit ? Block(player) : null;

    /// <summary>
    /// El goblin está parado en la entrada de la salida que protege: intentar pisar su cuadro
    /// caminando con W/A/S/D también es intentar usar esa salida.
    /// </summary>
    public override ActionResult? ReactToApproach(Player player) => Block(player);

    /// <summary>Sano: queda herido y no pasa. Ya herido: derrota.</summary>
    private ActionResult? Block(Player player)
    {
        if (!IsActive)
            return null;

        if (player.Condition == HealthState.Healthy)
        {
            player.Wound();
            return ActionResult.Fail("The goblin leaps in front of you and slashes you with its dagger! "
                                   + "You are WOUNDED and cannot get past.");
        }

        player.Die();
        return ActionResult.Fail("Already wounded, you try to push past the goblin. It strikes again... "
                               + "You have been defeated by the goblin.");
    }

    public override ActionResult? ReactToWeapon(Player player)
    {
        if (!IsActive)
            return null;

        IsActive = false;
        return ActionResult.Ok("You swing the sword at the goblin! It shrieks, drops its dagger and cowers "
                             + "in a corner. The way is clear.");
    }

    /// <summary>La salida que protege.</summary>
    public Exit GuardedExit => _guardedExit;

    public override string Describe() => IsActive
        ? $"¡{WithKeyword("Un goblin")} gruñe y bloquea el pasaje al {_guardedExit.Direction.ToSpanish()}!"
        : "Un goblin derrotado tiembla en un rincón.";

    public override char? MapSymbol => IsActive ? 'G' : 'g';

    public override string? MapTile => IsActive ? "GO" : "go";
}

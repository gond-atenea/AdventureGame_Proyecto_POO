namespace AdventureGame;

/// <summary>
/// Grue: la amenaza de la oscuridad. Nunca se ve. Game le avisa cuando el jugador hace una
/// acción insegura en una sala oscura sin luz, y el Grue lo devora.
/// </summary>
public sealed class Grue : Creature
{
    public Grue()
        : base("grue", "A sinister, lurking presence in the dark.")
    {
    }

    public override bool IsVisible => false;

    public override ActionResult? ReactToUnsafeAction(Player player)
    {
        player.Die();
        return ActionResult.Fail("Something slithers in the darkness... You have been eaten by a grue.");
    }

    public override string Describe() => "You sense something lurking in the dark.";
}

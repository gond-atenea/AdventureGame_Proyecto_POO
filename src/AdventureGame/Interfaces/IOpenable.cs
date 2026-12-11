namespace AdventureGame;

/// <summary>
/// El objeto responde al comando OPEN. Lo implementa LockableObject
/// (y por herencia Door y TreasureChest).
/// </summary>
public interface IOpenable
{
    bool IsOpen { get; }

    ActionResult Open(Player player);
}

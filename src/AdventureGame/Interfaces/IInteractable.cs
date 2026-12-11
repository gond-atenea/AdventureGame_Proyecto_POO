namespace AdventureGame;

/// <summary>El objeto responde al comando INTERACT (en este juego, solo Lever).</summary>
public interface IInteractable
{
    ActionResult Interact(Player player);
}

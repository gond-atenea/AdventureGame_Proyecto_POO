namespace AdventureGame;

/// <summary>El objeto responde al comando USE. Lo implementan Lamp, Potion y Weapon.</summary>
public interface IUsable
{
    ActionResult Use(Player player);
}

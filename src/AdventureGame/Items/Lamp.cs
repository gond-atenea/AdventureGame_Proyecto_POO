namespace AdventureGame;

/// <summary>
/// Lámpara: se enciende y apaga con USE (IUsable) y da luz mientras está encendida (ILightSource).
/// Ilumina la sala donde esté: en el inventario del jugador o en el suelo.
/// </summary>
public sealed class Lamp : Item, IUsable, ILightSource
{
    public Lamp()
        : base("lamp", "A brass oil lamp.", "brass lamp", "lantern", "light")
    {
    }

    public bool IsLit { get; private set; }

    public bool IsProvidingLight() => IsLit;

    public ActionResult Use(Player player)
    {
        IsLit = !IsLit;
        return ActionResult.Ok(IsLit
            ? "You switch the lamp on. A warm light fills the room."
            : "You switch the lamp off.");
    }

    public override string Describe() =>
        WithKeyword(IsLit ? "una lámpara de latón, encendida" : "una lámpara de latón, apagada");

    public override char? MapSymbol => 'L';

    public override string? MapTile => "LA";
}

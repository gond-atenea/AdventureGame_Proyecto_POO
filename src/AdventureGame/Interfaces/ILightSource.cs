namespace AdventureGame;

/// <summary>
/// El objeto puede dar luz. Una fuente de luz ilumina la sala donde está,
/// ya sea en el inventario del jugador o en el suelo (ver Room.IsIlluminatedFor).
/// </summary>
public interface ILightSource
{
    bool IsProvidingLight();
}

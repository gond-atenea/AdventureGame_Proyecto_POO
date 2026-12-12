namespace AdventureGame;

/// <summary>Tipos de comandos que el parser reconoce.</summary>
public enum CommandType
{
    Unknown,
    Go,      // GO NORTH: pasar a la sala vecina por esa salida.
    Step,    // W/A/S/D: caminar cuadro por cuadro.
    Look,
    Take,
    Drop,
    Use,
    Open,
    Interact,
    Inventory,
    Map,
    Help,
    Quit
}

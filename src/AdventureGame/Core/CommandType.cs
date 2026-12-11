namespace AdventureGame;

/// <summary>Tipos de comandos que el parser reconoce.</summary>
public enum CommandType
{
    Unknown,
    Go,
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

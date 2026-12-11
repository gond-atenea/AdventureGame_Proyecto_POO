namespace AdventureGame;

/// <summary>
/// Controla el ciclo de cada comando:
///   1) Parse      -> CommandParser convierte el texto en un Command.
///   2) Validate   -> un comando INVÁLIDO (mal escrito) se rechaza aquí y NUNCA despierta al Grue.
///   3) Darkness   -> si la sala está oscura y el comando VÁLIDO es inseguro, reaccionan las criaturas
///                    (el Grue devora al jugador) aunque la acción no se hubiera podido completar.
///   4) Execute    -> se ejecuta la acción (puede fallar: "no hay espada aquí").
///   5) End check  -> ¿el jugador murió? ¿recogió el tesoro?
/// Game no escribe en la consola: devuelve ActionResult y Program decide cómo mostrarlo.
/// </summary>
public sealed class Game
{
    private readonly CommandParser _parser = new();

    public Game(Dungeon dungeon)
    {
        Dungeon = dungeon;
        Player = new Player(dungeon.StartRoom);
    }

    public Dungeon Dungeon { get; }

    public Player Player { get; }

    public GameState State { get; private set; } = GameState.Playing;

    public bool IsOver => State != GameState.Playing;

    public string Start() =>
        "Welcome to the Adventure Game!\n"
        + "Find the treasure hidden somewhere in this dungeon. Beware of the dark...\n"
        + "Type HELP for a list of commands.\n\n"
        + Player.CurrentRoom.Describe(Player);

    public ActionResult ProcessCommand(string? input)
    {
        if (IsOver)
            return ActionResult.Fail("The game is over.");

        // 1) Parse
        Command command = _parser.Parse(input);

        // 2) Validate: un comando inválido no es una acción, así que no tiene consecuencias.
        if (!command.IsValid)
            return ActionResult.Fail(command.ErrorMessage);

        // 3) Regla de oscuridad: se comprueba ANTES de ejecutar.
        if (!Player.CurrentRoom.IsIlluminatedFor(Player) && IsUnsafeInDarkness(command))
        {
            ActionResult? darknessResult = ApplyDarknessDanger();
            if (darknessResult is not null)
            {
                UpdateState();
                return darknessResult;
            }
        }

        // 4) Execute
        ActionResult result = Execute(command);

        // 5) End check
        UpdateState();
        Player.LookAround(); // Recuerda lo que hay en la sala si ahora está iluminada (para el mapa).
        return result;
    }

    /// <summary>
    /// Mapa actual del calabozo. Program lo muestra tras cada movimiento (ventana alrededor del jugador);
    /// el comando MAP muestra todo lo explorado (fullMap = true).
    /// </summary>
    public string RenderMap(bool fullMap = false) => Dungeon.TileMap is not null
        ? TileMapRenderer.Render(Dungeon, Player, fullMap)   // Plano de Data/dungeon-map.txt.
        : DungeonMap.Render(Dungeon, Player);                // Calabozos sin plano (por ejemplo, en pruebas).

    public string EndMessage => State switch
    {
        GameState.Won => "*** VICTORY! You escaped with the treasure. Congratulations! ***",
        GameState.Defeated => "*** GAME OVER. You have been defeated. ***",
        GameState.Quit => "You leave the dungeon. Goodbye!",
        _ => string.Empty
    };

    /// <summary>
    /// En una sala oscura sin luz, solo son seguros:
    ///   - QUIT y HELP (no son acciones dentro del mundo),
    ///   - GO hacia la sala de la que vino el jugador,
    ///   - USE de una fuente de luz que el jugador LLEVA (para encenderla).
    /// Cualquier otro comando VÁLIDO es inseguro, aunque luego no se pudiera completar
    /// (por ejemplo TAKE SWORD cuando no hay espada, o GO WEST cuando no hay salida).
    /// </summary>
    private bool IsUnsafeInDarkness(Command command) => command.Type switch
    {
        CommandType.Quit or CommandType.Help => false,
        CommandType.Go => !IsWayBack(command.Direction),
        CommandType.Use => Player.Inventory.FindByName(command.Argument) is not ILightSource,
        _ => true
    };

    private bool IsWayBack(Direction direction)
    {
        Exit? exit = Player.CurrentRoom.GetExit(direction);
        return exit is not null && Player.PreviousRoom is not null && exit.Destination == Player.PreviousRoom;
    }

    /// <summary>Polimorfismo: cada criatura decide si reacciona a la acción insegura.</summary>
    private ActionResult? ApplyDarknessDanger()
    {
        foreach (Creature creature in Player.CurrentRoom.Creatures)
        {
            ActionResult? reaction = creature.ReactToUnsafeAction(Player);
            if (reaction is not null)
                return reaction;
        }

        return null;
    }

    private ActionResult Execute(Command command) => command.Type switch
    {
        CommandType.Go => HandleGo(command.Direction),
        CommandType.Look => ActionResult.Ok(Player.CurrentRoom.Describe(Player)),
        CommandType.Take => HandleTake(command.Argument),
        CommandType.Drop => HandleDrop(command.Argument),
        CommandType.Use => HandleUse(command.Argument),
        CommandType.Open => HandleOpen(command.Argument),
        CommandType.Interact => HandleInteract(command.Argument),
        CommandType.Inventory => ActionResult.Ok(Player.Inventory.Describe()),
        CommandType.Map => ActionResult.Ok(RenderMap(fullMap: true)),
        CommandType.Help => ActionResult.Ok(HelpText),
        CommandType.Quit => HandleQuit(),
        _ => ActionResult.Fail("I don't understand that.")
    };

    private ActionResult HandleGo(Direction direction)
    {
        Room room = Player.CurrentRoom;
        Exit? exit = room.GetExit(direction);
        if (exit is null)
            return ActionResult.Fail($"You can't go {direction.ToText()} from here.");

        // Las criaturas pueden impedir el paso (el Goblin).
        foreach (Creature creature in room.Creatures)
        {
            ActionResult? reaction = creature.ReactToExitAttempt(exit, Player);
            if (reaction is not null)
                return reaction;
        }

        if (!exit.CanTraverse())
        {
            string doorName = exit.Door?.Name ?? "way";
            string state = exit.Door is { IsLocked: true } ? "closed and locked" : "closed";
            return ActionResult.Fail($"The {doorName} is {state}. Try OPEN {doorName.ToUpperInvariant()}.");
        }

        Player.MoveTo(exit.Destination);
        return ActionResult.Ok(exit.Destination.Describe(Player));
    }

    private ActionResult HandleTake(string name)
    {
        Room room = Player.CurrentRoom;
        Item? item = room.FindItem(name);

        if (item is null)
        {
            if (Player.Inventory.FindByName(name) is not null)
                return ActionResult.Fail($"You already have the {name}.");
            if (room.FindObject(name) is { } fixedObject)
                return ActionResult.Fail($"The {fixedObject.Name} can't be taken.");
            return ActionResult.Fail($"There is no {name} here.");
        }

        Player.TakeItem(item);
        return ActionResult.Ok(item is Treasure
            ? "You gather up the treasure!"
            : $"Taken: {item.Name}.");
    }

    private ActionResult HandleDrop(string name)
    {
        Item? item = Player.Inventory.FindByName(name);
        if (item is null)
            return ActionResult.Fail($"You are not carrying a {name}.");

        Player.DropItem(item);
        return ActionResult.Ok($"Dropped: {item.Name}.");
    }

    private ActionResult HandleUse(string name)
    {
        Item? item = Player.Inventory.FindByName(name);
        if (item is null)
        {
            if (Player.CurrentRoom.FindItem(name) is { } onFloor)
                return ActionResult.Fail($"You need to pick up the {onFloor.Name} first.");
            if (Player.CurrentRoom.FindObject(name) is { } fixedObject)
                return ActionResult.Fail($"You can't use the {fixedObject.Name}. Try OPEN or INTERACT.");
            return ActionResult.Fail($"You don't have a {name}.");
        }

        if (item is not IUsable usable)
        {
            string hint = item is Key ? " Keys work automatically when you OPEN something." : string.Empty;
            return ActionResult.Fail($"You can't use the {item.Name}.{hint}");
        }

        return usable.Use(Player);
    }

    private ActionResult HandleOpen(string name)
    {
        GameObject? target = (GameObject?)Player.CurrentRoom.FindObject(name)
                             ?? Player.CurrentRoom.FindItem(name)
                             ?? Player.Inventory.FindByName(name);

        return target switch
        {
            IOpenable openable => openable.Open(Player),
            null => ActionResult.Fail($"There is no {name} here."),
            _ => ActionResult.Fail($"The {target.Name} can't be opened.")
        };
    }

    private ActionResult HandleInteract(string name)
    {
        GameObject? target = (GameObject?)Player.CurrentRoom.FindObject(name)
                             ?? Player.CurrentRoom.FindItem(name)
                             ?? Player.Inventory.FindByName(name);

        return target switch
        {
            IInteractable interactable => interactable.Interact(Player),
            null => ActionResult.Fail($"There is no {name} here."),
            _ => ActionResult.Fail($"Nothing happens when you interact with the {target.Name}.")
        };
    }

    private ActionResult HandleQuit()
    {
        State = GameState.Quit;
        return ActionResult.Ok("You give up the quest.");
    }

    private void UpdateState()
    {
        if (State == GameState.Quit)
            return;

        if (!Player.IsAlive)
            State = GameState.Defeated;
        else if (Dungeon.Treasure.IsCollected)
            State = GameState.Won;
    }

    public const string HelpText =
        "Commands:\n"
        + "  GO <north|south|east|west>  (or just N, S, E, W)\n"
        + "  LOOK                        describe the room\n"
        + "  TAKE <item>  /  DROP <item>\n"
        + "  USE <item>                  lamp, potion, sword\n"
        + "  OPEN <thing>                doors and chests (keys are used automatically)\n"
        + "  INTERACT <thing>            levers (also PULL)\n"
        + "  INVENTORY (I)               list what you carry\n"
        + "  MAP                         show the rooms you have explored\n"
        + "  HELP  /  QUIT";
}

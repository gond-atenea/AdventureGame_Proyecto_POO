namespace AdventureGame;

/// <summary>
/// Controla el ciclo de cada comando:
///   1) Parse      -> CommandParser convierte el texto en un Command.
///   2) Validate   -> un comando INVÁLIDO (mal escrito) se rechaza aquí y NUNCA despierta al Grue.
///   3) Darkness   -> si la sala está oscura y el comando VÁLIDO es inseguro, reaccionan las criaturas
///                    (el Grue devora al jugador) aunque la acción no se hubiera podido completar.
///   4) Execute    -> se ejecuta la acción (puede fallar: "la espada está lejos").
///   5) End check  -> ¿el jugador murió? ¿recogió el tesoro?
/// Game no escribe en la consola: devuelve ActionResult y Program decide cómo mostrarlo.
/// </summary>
public sealed class Game
{
    private readonly CommandParser _parser = new();

    public Game(Dungeon dungeon)
    {
        Dungeon = dungeon;
        Player = new Player(dungeon);
    }

    public Dungeon Dungeon { get; }

    public Player Player { get; }

    public GameState State { get; private set; } = GameState.Playing;

    public bool IsOver => State != GameState.Playing;

    /// <summary>Historia de introducción (Program la muestra antes de empezar).</summary>
    public string Intro() => Story.FramedIntro();

    /// <summary>Primera descripción de la partida.</summary>
    public string Start() =>
        "Escribe HELP para ver los comandos (se escriben en inglés).\n\n"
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
    /// el comando MAP muestra el plano completo (fullMap = true).
    /// </summary>
    public string RenderMap(bool fullMap = false) => TileMapRenderer.Render(Dungeon, Player, fullMap);

    public string EndMessage => State switch
    {
        GameState.Won => Story.Victory,
        GameState.Defeated => Story.Defeat,
        GameState.Quit => Story.Quit,
        _ => string.Empty
    };

    /// <summary>
    /// En una sala oscura sin luz, solo son seguros:
    ///   - QUIT y HELP (no son acciones dentro del mundo),
    ///   - USE de una fuente de luz que el jugador LLEVA (para encenderla),
    ///   - volver por donde entró: GO hacia la sala de la que vino, o W/A/S/D desandando el camino
    ///     de entrada cuadro por cuadro hasta salir.
    /// Cualquier otro comando VÁLIDO es inseguro, aunque luego no se pudiera completar
    /// (por ejemplo TAKE SWORD cuando no hay espada, o GO WEST contra una pared).
    /// </summary>
    private bool IsUnsafeInDarkness(Command command) => command.Type switch
    {
        CommandType.Quit or CommandType.Help => false,
        CommandType.Go => !IsGoBack(command.Direction),
        CommandType.Step => !IsWayBack(command.Direction, command.Steps),
        CommandType.Use => Player.Inventory.FindByName(command.Argument) is not ILightSource,
        _ => true
    };

    /// <summary>¿GO en esa dirección lleva de vuelta a la sala (o por el pasillo) por donde entró?</summary>
    private bool IsGoBack(Direction direction)
    {
        (Room source, Exit? exit) = FindExit(direction);
        if (exit is null || Player.PreviousRoom is not { } previous)
            return false;
        return exit.Destination == previous || previous == Dungeon.CorridorBetween(source, exit.Destination);
    }

    /// <summary>¿Cada paso del movimiento vuelve sobre el camino de entrada, hasta salir de la sala oscura?</summary>
    private bool IsWayBack(Direction direction, int steps)
    {
        List<Tile> trail = Player.Trail.ToList();
        Tile position = Player.Position;
        for (int i = 0; i < steps; i++)
        {
            Tile next = position.Step(direction);
            if (trail.Count == 0 || trail[^1] != next)
                return false;
            trail.RemoveAt(trail.Count - 1);
            position = next;
            if (!Player.CurrentRoom.ContainsTile(next))
                return true; // Ya salió de la sala oscura: el resto del camino es seguro.
        }
        return true;
    }

    /// <summary>Polimorfismo: cada criatura de la sala decide si reacciona a la acción insegura.</summary>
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
        CommandType.Step => HandleStep(command.Direction, command.Steps),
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

    /// <summary>
    /// La salida en esa dirección. Desde una sala, su salida. Desde un pasillo, la salida que el pasillo
    /// representa (por ejemplo, en el pasillo entre el Gran Salón y la Biblioteca, NORTH lleva a la Biblioteca).
    /// </summary>
    private (Room Source, Exit? Exit) FindExit(Direction direction)
    {
        Room here = Player.CurrentRoom;
        if (!here.IsCorridor)
            return (here, here.GetExit(direction));

        List<Room> ends = Dungeon.RoomsTouching(here).ToList();
        foreach (Room room in ends)
        {
            Exit? exit = room.GetExit(direction);
            if (exit is not null && ends.Contains(exit.Destination))
                return (room, exit);
        }

        return (here, null);
    }

    /// <summary>
    /// GO: pasa directamente a la sala vecina por la salida de esa dirección y aparece en su entrada.
    /// Lo pueden impedir: que no haya salida (o siga oculta), el goblin que la protege o una puerta cerrada.
    /// </summary>
    private ActionResult HandleGo(Direction direction)
    {
        (Room source, Exit? exit) = FindExit(direction);
        if (exit is null)
            return ActionResult.Fail($"You can't go {direction.ToText()} from here.");

        // Las criaturas pueden impedir el paso (el goblin que protege esa salida).
        foreach (Creature creature in Dungeon.Things().Select(t => t.Thing).OfType<Creature>())
        {
            ActionResult? reaction = creature.ReactToExitAttempt(exit, Player);
            if (reaction is not null)
                return reaction;
        }

        if (!exit.CanTraverse())
        {
            string state = exit.Door is { IsLocked: true } ? "closed and locked" : "closed";
            return ActionResult.Fail($"The {exit.Door?.Name ?? "way"} is {state}. Walk next to it (W/A/S/D) and OPEN it.");
        }

        Room destination = exit.Destination;
        Room? corridor = Dungeon.CorridorBetween(source, destination);
        Tile arrival = Dungeon.ArrivalTile(source, destination);
        Room outside = corridor ?? source;
        Tile doorway = Enum.GetValues<Direction>().Select(arrival.Step).First(outside.ContainsTile);

        Player.JumpTo(destination, arrival, doorway, corridor);
        return ActionResult.Ok(destination.Describe(Player));
    }

    /// <summary>
    /// W/A/S/D: avanza hasta <paramref name="steps"/> cuadros. Se detiene antes si:
    ///   - hay una pared o una puerta cerrada en el camino,
    ///   - una criatura reacciona (el goblin hiere o derrota),
    ///   - el jugador entra a otra sala o pasillo (para mostrar su descripción).
    /// </summary>
    private ActionResult HandleStep(Direction direction, int steps)
    {
        int walked = 0;
        Room startArea = Player.CurrentRoom;

        for (int i = 0; i < steps; i++)
        {
            Tile next = Player.Position.Step(direction);

            // Las criaturas que están en ese cuadro pueden impedir el paso (el goblin).
            foreach (Creature creature in Dungeon.ThingsNear(next).OfType<Creature>().Where(c => c.Position == next))
            {
                ActionResult? reaction = creature.ReactToApproach(Player);
                if (reaction is not null)
                    return reaction;
            }

            string? blocker = Dungeon.BlockerAt(next);
            if (blocker is not null)
            {
                string why = $"There is {blocker} to the {direction.ToText()}.";
                if (walked == 0)
                    return ActionResult.Fail($"You can't go {direction.ToText()} from here. {why}");
                return ActionResult.Ok($"You walk {walked} step(s) {direction.ToText()}. {why}");
            }

            Player.StepTo(next, Dungeon.RoomAt(next)!);
            walked++;

            if (Player.CurrentRoom != startArea)
                return ActionResult.Ok(Player.CurrentRoom.Describe(Player));
        }

        return ActionResult.Ok($"You walk {walked} step(s) {direction.ToText()}." + ReachHint());
    }

    /// <summary>Después de caminar, recuerda lo que quedó al alcance.</summary>
    private string ReachHint()
    {
        List<string> near = Player.ThingsInReach().Select(o => o.Name.ToUpperInvariant()).ToList();
        return near.Count == 0 ? string.Empty : " Within reach: " + string.Join(", ", near) + ".";
    }

    /// <summary>Busca por nombre algo que esté al alcance (en cruz o en el mismo cuadro).</summary>
    private GameObject? FindInReach(string name) => Player.ThingsInReach().FirstOrDefault(o => o.Matches(name));

    /// <summary>Busca por nombre algo visible en la sala actual aunque esté lejos.</summary>
    private GameObject? FindInRoom(string name) =>
        Player.CurrentRoom.Items.Cast<GameObject>()
            .Concat(Player.CurrentRoom.Objects)
            .Concat(Player.CurrentRoom.Creatures.Where(c => c.IsVisible))
            .FirstOrDefault(o => o.Matches(name));

    private ActionResult TooFar(GameObject thing) =>
        ActionResult.Fail($"The {thing.Name} is too far away. Walk next to it first (north, south, east or west of it).");

    private ActionResult HandleTake(string name)
    {
        GameObject? target = FindInReach(name);

        if (target is null)
        {
            if (Player.Inventory.FindByName(name) is not null)
                return ActionResult.Fail($"You already have the {name}.");
            if (FindInRoom(name) is { } far)
                return TooFar(far);
            return ActionResult.Fail($"There is no {name} here.");
        }

        if (target is not Item item)
            return ActionResult.Fail($"The {target.Name} can't be taken.");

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
            GameObject? seen = FindInReach(name) ?? FindInRoom(name);
            if (seen is Item onFloor)
                return ActionResult.Fail($"You need to pick up the {onFloor.Name} first.");
            if (seen is not null)
                return ActionResult.Fail($"You can't use the {seen.Name}. Try OPEN or INTERACT.");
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
        GameObject? target = FindInReach(name) ?? Player.Inventory.FindByName(name);
        if (target is null)
            return FindInRoom(name) is { } far ? TooFar(far) : ActionResult.Fail($"There is no {name} here.");

        return target is IOpenable openable
            ? openable.Open(Player)
            : ActionResult.Fail($"The {target.Name} can't be opened.");
    }

    private ActionResult HandleInteract(string name)
    {
        GameObject? target = FindInReach(name) ?? Player.Inventory.FindByName(name);
        if (target is null)
            return FindInRoom(name) is { } far ? TooFar(far) : ActionResult.Fail($"There is no {name} here.");

        return target is IInteractable interactable
            ? interactable.Interact(Player)
            : ActionResult.Fail($"Nothing happens when you interact with the {target.Name}.");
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
        + "  GO <north|south|east|west>  go to the next room through that exit (or just NORTH)\n"
        + "  W / A / S / D [steps]       walk one square up / left / down / right, or several: D 5\n"
        + "  LOOK                        describe the room\n"
        + "  TAKE <item>  /  DROP <item>  stand next to it (up, down, left or right)\n"
        + "  USE <item>                  lamp, potion, sword\n"
        + "  OPEN <thing>                doors and chests (keys are used automatically)\n"
        + "  INTERACT <thing>            levers (also PULL)\n"
        + "  INVENTORY (I)               list what you carry\n"
        + "  MAP                         show the whole dungeon plan\n"
        + "  HELP  /  QUIT";
}

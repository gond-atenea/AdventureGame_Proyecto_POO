using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

/// <summary>BONO: comando MAP y mapa automático dibujado sobre el plano (Data/dungeon-map.txt).</summary>
public class MapTests
{
    // Semilla 6: lamp = Sala del Pozo, sword = Gran Salón, potion = Catacumbas (oscura).
    private static Game NewGame() => new(Dungeon.CreateBaseDungeon(6));

    /// <summary>Solo el dibujo: sin la línea de estado (primera) ni la leyenda (al final).</summary>
    private static string Drawing(string map) =>
        string.Join("\n", map.Replace("\r", "").Split('\n').Skip(1).TakeWhile(l => !l.StartsWith("Leyenda")));

    [Fact]
    public void Map_shows_the_player_the_current_room_and_the_dungeon_exit()
    {
        Game game = NewGame();

        ActionResult result = game.ProcessCommand("map");

        Assert.True(result.Success);
        Assert.Contains("Sala: Entrada", result.Message);
        Assert.Contains("PL", Drawing(result.Message));
        Assert.Contains("<>", Drawing(result.Message)); // Salida del calabozo.
        Assert.Contains("[]", Drawing(result.Message)); // Paredes.
    }

    [Fact]
    public void Map_command_shows_the_whole_dungeon_from_the_start()
    {
        Game game = NewGame();
        TileMap plan = game.Dungeon.TileMap!;

        string[] rows = Drawing(game.ProcessCommand("map").Message).Split('\n');

        Assert.Equal(plan.Height, rows.Length);
        Assert.Equal(2 * plan.Width, rows.Max(r => r.Length));
        Assert.Contains(rows, r => r.Contains("PL"));
        Assert.DoesNotContain("PO", string.Join("\n", rows)); // La poción está en una sala que aún no viste.
    }

    [Fact]
    public void Hidden_passage_looks_like_a_wall_on_the_full_map_until_the_lever_is_pulled()
    {
        Game game = NewGame();
        game.Player.Inventory.Add(new Key("iron key", "test", DungeonFactory.IronKeyId));
        foreach (string command in new[] { "north", "open door", "north" })
            game.ProcessCommand(command);
        string Tile(int x, int y) => Drawing(game.RenderMap(fullMap: true)).Split('\n')[y].PadRight(200).Substring(2 * x, 2);

        Assert.Equal("[]", Tile(38, 10)); // Cuadro del pasillo secreto Library -> Treasury.

        game.ProcessCommand("interact lever");

        Assert.Equal("  ", Tile(38, 10));
    }

    [Fact]
    public void Map_shows_items_and_creatures_of_rooms_seen_with_light()
    {
        Game game = NewGame();
        game.ProcessCommand("north");

        string drawing = Drawing(game.RenderMap());

        Assert.Contains("SW", drawing); // Espada.
        Assert.Contains("GO", drawing); // Goblin.
    }

    [Fact]
    public void Map_symbols_update_when_things_change()
    {
        Game game = NewGame();
        game.ProcessCommand("north");
        game.ProcessCommand("take sword");
        game.ProcessCommand("use sword");

        string map = game.RenderMap();

        Assert.DoesNotContain("SW", Drawing(map));
        Assert.DoesNotContain("GO", Drawing(map));
        Assert.Contains("go", Drawing(map));
        Assert.Contains("Llevas: SW", map);
    }

    [Fact]
    public void Map_does_not_reveal_the_contents_of_a_dark_room_until_it_is_lit()
    {
        Game game = NewGame();
        game.ProcessCommand("north");
        game.ProcessCommand("west");
        game.ProcessCommand("take lamp");
        game.ProcessCommand("north"); // Catacombs, oscuro, lámpara apagada.

        string dark = Drawing(game.RenderMap(fullMap: true));
        Assert.Contains("..", dark);
        Assert.DoesNotContain("PO", dark);

        game.ProcessCommand("use lamp");

        string lit = Drawing(game.RenderMap(fullMap: true));
        Assert.DoesNotContain("..", lit);
        Assert.Contains("PO", lit);
    }

    [Fact]
    public void Closed_door_is_drawn_and_disappears_when_opened()
    {
        Game game = NewGame();
        game.ProcessCommand("north");
        Assert.Contains("::", Drawing(game.RenderMap()));

        game.Player.Inventory.Add(new Key("iron key", "test", DungeonFactory.IronKeyId));
        game.ProcessCommand("open door");

        Assert.DoesNotContain("::", Drawing(game.RenderMap()));
    }

    [Fact]
    public void The_grue_has_no_map_symbol()
    {
        Assert.Null(new Grue().MapSymbol);
        Assert.Null(new Grue().MapTile);
    }

    [Fact]
    public void Automatic_map_is_a_window_around_the_player()
    {
        Game game = NewGame();
        game.ProcessCommand("north");

        string[] window = Drawing(game.RenderMap()).Split('\n');
        string[] full = Drawing(game.RenderMap(fullMap: true)).Split('\n');

        Assert.True(window.Length <= 2 * TileMapRenderer.ViewRadiusY + 1);
        Assert.True(window.All(l => l.Length <= 2 * (2 * TileMapRenderer.ViewRadiusX + 1)));
        Assert.Contains(window, l => l.Contains("PL"));
        Assert.True(full.Length > window.Length); // MAP muestra más que la ventana.
    }

    [Fact]
    public void Map_command_does_not_change_the_game()
    {
        Game game = NewGame();

        game.ProcessCommand("map");

        Assert.Equal(GameState.Playing, game.State);
        Assert.Same(game.Dungeon.StartRoom, game.Player.CurrentRoom);
    }

    [Fact]
    public void Dungeons_without_a_tile_map_use_the_simple_grid_map()
    {
        var world = new TestWorld();
        world.Hall.AddItem(new Weapon());

        string map = world.Game.RenderMap();

        Assert.Contains("[*Hall", map);
        Assert.Contains("S", map);
    }
}

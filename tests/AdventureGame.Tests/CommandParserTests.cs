namespace AdventureGame.Tests;

public class CommandParserTests
{
    private readonly CommandParser _parser = new();

    [Theory]
    [InlineData("go north", Direction.North)]
    [InlineData("GO NORTH", Direction.North)]
    [InlineData("  Go   South ", Direction.South)]
    [InlineData("go e", Direction.East)]
    [InlineData("west", Direction.West)]
    public void Go_commands_are_case_insensitive_and_accept_shortcuts(string input, Direction expected)
    {
        Command command = _parser.Parse(input);

        Assert.Equal(CommandType.Go, command.Type);
        Assert.Equal(expected, command.Direction);
    }

    [Theory]
    [InlineData("take lamp", CommandType.Take, "lamp")]
    [InlineData("TAKE THE LAMP", CommandType.Take, "lamp")]
    [InlineData("get iron key", CommandType.Take, "iron key")]
    [InlineData("drop sword", CommandType.Drop, "sword")]
    [InlineData("use potion", CommandType.Use, "potion")]
    [InlineData("open chest", CommandType.Open, "chest")]
    [InlineData("pull lever", CommandType.Interact, "lever")]
    [InlineData("interact lever", CommandType.Interact, "lever")]
    public void Commands_with_an_object_keep_the_argument(string input, CommandType type, string argument)
    {
        Command command = _parser.Parse(input);

        Assert.Equal(type, command.Type);
        Assert.Equal(argument, command.Argument);
    }

    [Theory]
    [InlineData("look", CommandType.Look)]
    [InlineData("i", CommandType.Inventory)]
    [InlineData("inventory", CommandType.Inventory)]
    [InlineData("map", CommandType.Map)]
    [InlineData("help", CommandType.Help)]
    [InlineData("quit", CommandType.Quit)]
    public void Commands_without_an_object_are_recognized(string input, CommandType type)
    {
        Assert.Equal(type, _parser.Parse(input).Type);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("dance")]
    [InlineData("go")]
    [InlineData("go up")]
    [InlineData("take")]
    [InlineData("use")]
    [InlineData("look lamp")]
    public void Malformed_commands_are_invalid(string input)
    {
        Command command = _parser.Parse(input);

        Assert.False(command.IsValid);
        Assert.Equal(CommandType.Unknown, command.Type);
        Assert.NotEqual(string.Empty, command.ErrorMessage);
    }

    [Fact]
    public void Null_input_is_invalid()
    {
        Assert.False(_parser.Parse(null).IsValid);
    }

    [Theory]
    [InlineData("w", Direction.North, 1)]
    [InlineData("a", Direction.West, 1)]
    [InlineData("s", Direction.South, 1)]
    [InlineData("d", Direction.East, 1)]
    [InlineData("D 5", Direction.East, 5)]
    [InlineData("w 20", Direction.North, 20)]
    [InlineData("walk south 2", Direction.South, 2)]
    [InlineData("move west 3", Direction.West, 3)]
    public void Wasd_commands_walk_a_number_of_squares(string input, Direction direction, int steps)
    {
        Command command = _parser.Parse(input);

        Assert.Equal(CommandType.Step, command.Type);
        Assert.Equal(direction, command.Direction);
        Assert.Equal(steps, command.Steps);
    }

    [Theory]
    [InlineData("d 0")]
    [InlineData("d 21")]
    [InlineData("a -2")]
    [InlineData("s many")]
    [InlineData("w 2 3")]
    [InlineData("go north 3")]   // GO siempre pasa a la sala vecina: no lleva número.
    [InlineData("n")]            // Las letras solas son W/A/S/D; N no es un comando.
    public void Invalid_movement_commands_are_rejected(string input)
    {
        Assert.False(_parser.Parse(input).IsValid);
    }
}

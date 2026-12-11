namespace AdventureGame.Tests;

public class CommandParserTests
{
    private readonly CommandParser _parser = new();

    [Theory]
    [InlineData("go north", Direction.North)]
    [InlineData("GO NORTH", Direction.North)]
    [InlineData("  Go   South ", Direction.South)]
    [InlineData("move e", Direction.East)]
    [InlineData("west", Direction.West)]
    [InlineData("n", Direction.North)]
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
}

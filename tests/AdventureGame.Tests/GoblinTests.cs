using AdventureGame.Tests.Helpers;

namespace AdventureGame.Tests;

public class GoblinTests
{
    private static (TestWorld World, Goblin Goblin) WorldWithGoblin()
    {
        var world = new TestWorld();
        // El goblin del Hall protege la salida al este (Side Room).
        Exit guarded = world.Hall.GetExit(Direction.East)!;
        var goblin = new Goblin(guarded);
        world.Hall.AddCreature(goblin);
        return (world, goblin);
    }

    [Fact]
    public void Healthy_player_is_wounded_and_does_not_pass()
    {
        (TestWorld world, _) = WorldWithGoblin();

        ActionResult result = world.Do("go east");

        Assert.False(result.Success);
        Assert.Equal(HealthState.Wounded, world.Player.Condition);
        Assert.True(world.Player.IsAlive);
        Assert.Same(world.Hall, world.Player.CurrentRoom);
    }

    [Fact]
    public void Wounded_player_is_defeated_when_trying_again()
    {
        (TestWorld world, _) = WorldWithGoblin();
        world.Do("go east");

        world.Do("go east");

        Assert.False(world.Player.IsAlive);
        Assert.Equal(GameState.Defeated, world.Game.State);
    }

    [Fact]
    public void Goblin_only_guards_its_own_exit()
    {
        (TestWorld world, _) = WorldWithGoblin();
        world.AddLamp(carried: true, lit: true);

        Assert.True(world.Do("go north").Success);
        Assert.Equal(HealthState.Healthy, world.Player.Condition);
    }

    [Fact]
    public void Using_the_sword_makes_the_goblin_inactive_and_the_exit_passable()
    {
        (TestWorld world, Goblin goblin) = WorldWithGoblin();
        world.Hall.AddItem(new Weapon());
        world.Do("take sword");

        Assert.True(world.Do("use sword").Success);
        Assert.False(goblin.IsActive);
        Assert.True(world.Do("go east").Success);
        Assert.Equal(HealthState.Healthy, world.Player.Condition);
    }

    [Fact]
    public void Wounded_player_can_heal_and_then_defeat_the_goblin()
    {
        (TestWorld world, _) = WorldWithGoblin();
        world.Hall.AddItem(new Weapon());
        world.Hall.AddItem(new Potion());
        world.DoAll("take sword", "take potion", "go east");

        world.DoAll("use potion", "use sword");

        Assert.Equal(HealthState.Healthy, world.Player.Condition);
        Assert.True(world.Do("go east").Success);
    }
}

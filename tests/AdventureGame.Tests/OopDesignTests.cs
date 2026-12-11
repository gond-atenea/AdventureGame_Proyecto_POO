namespace AdventureGame.Tests;

/// <summary>
/// Corrección del profesor #3: las interfaces del diagrama coinciden con las implementaciones.
/// Estas pruebas fallan si alguien cambia la jerarquía sin actualizar el diseño.
/// </summary>
public class OopDesignTests
{
    [Theory]
    [InlineData(typeof(GameObject))]
    [InlineData(typeof(Item))]
    [InlineData(typeof(InteractiveObject))]
    [InlineData(typeof(LockableObject))]
    [InlineData(typeof(Creature))]
    public void Base_classes_are_abstract(Type type)
    {
        Assert.True(type.IsAbstract);
    }

    [Theory]
    [InlineData(typeof(Lamp), typeof(Item))]
    [InlineData(typeof(Key), typeof(Item))]
    [InlineData(typeof(Potion), typeof(Item))]
    [InlineData(typeof(Weapon), typeof(Item))]
    [InlineData(typeof(Treasure), typeof(Item))]
    [InlineData(typeof(Door), typeof(LockableObject))]
    [InlineData(typeof(TreasureChest), typeof(LockableObject))]
    [InlineData(typeof(Lever), typeof(InteractiveObject))]
    [InlineData(typeof(LockableObject), typeof(InteractiveObject))]
    [InlineData(typeof(Goblin), typeof(Creature))]
    [InlineData(typeof(Grue), typeof(Creature))]
    public void Inheritance_matches_the_design(Type type, Type baseType)
    {
        Assert.True(type.IsSubclassOf(baseType));
    }

    [Theory]
    [InlineData(typeof(Lamp), typeof(IUsable), true)]
    [InlineData(typeof(Lamp), typeof(ILightSource), true)]
    [InlineData(typeof(Potion), typeof(IUsable), true)]
    [InlineData(typeof(Weapon), typeof(IUsable), true)]
    [InlineData(typeof(Key), typeof(IUsable), false)]
    [InlineData(typeof(Treasure), typeof(IUsable), false)]
    [InlineData(typeof(LockableObject), typeof(IOpenable), true)]
    [InlineData(typeof(Door), typeof(IOpenable), true)]
    [InlineData(typeof(TreasureChest), typeof(IOpenable), true)]
    [InlineData(typeof(Lever), typeof(IInteractable), true)]
    [InlineData(typeof(Lever), typeof(IOpenable), false)]
    public void Interfaces_match_the_design(Type type, Type interfaceType, bool implements)
    {
        Assert.Equal(implements, interfaceType.IsAssignableFrom(type));
    }

    [Fact]
    public void Interfaces_declare_the_operations_described_in_the_design()
    {
        Assert.NotNull(typeof(IUsable).GetMethod(nameof(IUsable.Use)));
        Assert.NotNull(typeof(IOpenable).GetMethod(nameof(IOpenable.Open)));
        Assert.NotNull(typeof(IOpenable).GetProperty(nameof(IOpenable.IsOpen)));
        Assert.NotNull(typeof(IInteractable).GetMethod(nameof(IInteractable.Interact)));
        Assert.NotNull(typeof(ILightSource).GetMethod(nameof(ILightSource.IsProvidingLight)));
    }
}

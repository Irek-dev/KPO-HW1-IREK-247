using Xunit;
using ZOO;
using Assert = Xunit.Assert;

public class AnimalTests
{
    [Fact]
    public void CreateAnimal_ValidData_ShouldSucceed()
    {
        var animal = new TestAnimal("Лев", 5, AnimalType.Tiger);
        
        Assert.Equal("Лев", animal.Name);
        Assert.Equal(5, animal.Food);
        Assert.Equal(AnimalType.Tiger, animal.Type);
        Assert.True(animal.Health);
        Assert.True(animal.Number > 0);
    }

    [Fact]
    public void CreateAnimal_EmptyName_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => new TestAnimal("", 5, AnimalType.Tiger));
    }

    [Fact]
    public void CreateAnimal_NegativeFood_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => new TestAnimal("Лев", -1, AnimalType.Tiger));
    }

    [Fact]
    public void MarkAsSick_ShouldSetHealthToFalse()
    {
        var animal = new TestAnimal("Лев", 5, AnimalType.Tiger);
        
        animal.MarkAsSick();
        
        Assert.False(animal.Health);
    }

    [Fact]
    public void MarkAsHealthy_ShouldSetHealthToTrue()
    {
        var animal = new TestAnimal("Лев", 5, AnimalType.Tiger);
        animal.MarkAsSick();
        
        animal.MarkAsHealthy();
        
        Assert.True(animal.Health);
    }

    private class TestAnimal : Animal
    {
        public TestAnimal(string name, int food, AnimalType type) : base(name, food, type) { }
    }
}
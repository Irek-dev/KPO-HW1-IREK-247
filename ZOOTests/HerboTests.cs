using Xunit;
using ZOO;
using Assert = Xunit.Assert;

public class HerboTests
{
    [Fact]
    public void CreateHerbo_ValidKindness_ShouldSucceed()
    {
        var herbo = new TestHerbo("Кролик", 2, 7);
        
        Assert.Equal(7, herbo.Kindness);
        Assert.Equal("Кролик", herbo.Name);
    }

    [Fact]
    public void Herbo_WithKindness6_ShouldBeContactZooEligible()
    {
        var herbo = new TestHerbo("Кролик", 2, 6);
        
        Assert.True(herbo.Kindness > 5);
    }

    [Fact]
    public void Herbo_WithKindness5_ShouldNotBeContactZooEligible()
    {
        var herbo = new TestHerbo("Кролик", 2, 5);
        
        Assert.False(herbo.Kindness > 5);
    }

    private class TestHerbo : Herbo
    {
        public TestHerbo(string name, int food, int kindness) : base(name, food, AnimalType.Rabbit, kindness) { }
    }
}
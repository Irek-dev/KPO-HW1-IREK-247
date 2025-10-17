using Xunit;
using ZOO;
using Assert = Xunit.Assert;

public class ThingTests
{
    [Fact]
    public void CreateThing_ValidData_ShouldSucceed()
    {
        var thing = new TestThing("Стол");
        
        Assert.Equal("Стол", thing.Name);
        Assert.True(thing.Number > 0);
    }

    [Fact]
    public void CreateThing_EmptyName_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => new TestThing(""));
    }

    [Fact]
    public void Thing_ShouldImplementIInventory()
    {
        var thing = new TestThing("Стол");
        
        Assert.IsAssignableFrom<IInventory>(thing);
    }

    private class TestThing : Thing
    {
        public TestThing(string name) : base(name) { }
    }
}
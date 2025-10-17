using Xunit;
using ZOO;
using Assert = Xunit.Assert;

public class InventoryServiceTests
{
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _service = new InventoryService();
    }

    [Fact]
    public void PrintContactZooAnimals_ShouldFilterByKindness()
    {
        var animals = new List<Animal>
        {
            new Rabbit("Кролик1", 2, 7),
            new Monkey("Обезьяна1", 3, 4),
            new Rabbit("Кролик2", 2, 6),
            new Tiger("Тигр1", 10)
        };

        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        
        _service.PrintContactZooAnimals(animals);
        var output = stringWriter.ToString();

        Assert.Contains("Кролик1", output);
        Assert.Contains("Кролик2", output);
        Assert.DoesNotContain("Обезьяна1", output);
    }
}
using Moq;
using Xunit;
using ZOO;
using Assert = Xunit.Assert;

public class ZooTests
{
    private readonly Mock<IVeterinaryClinic> _clinicMock;
    private readonly Mock<IInventoryService> _inventoryServiceMock;
    private readonly Zoo _zoo;

    public ZooTests()
    {
        _clinicMock = new Mock<IVeterinaryClinic>();
        _inventoryServiceMock = new Mock<IInventoryService>();
        _zoo = new Zoo(_clinicMock.Object, _inventoryServiceMock.Object, "Тестовый зоопарк");
    }

    [Fact]
    public void AddAnimal_HealthyAnimal_ShouldAddToCollection()
    {
        var animal = new Rabbit("Кролик", 2, 7);
        _clinicMock.Setup(x => x.CanAcceptAnimal(animal)).Returns(true);

        var result = _zoo.AddAnimal(animal);

        Assert.True(result);
        Assert.Single(_zoo.Animals);
        Assert.Contains(animal, _zoo.Animals);
    }

    [Fact]
    public void AddAnimal_SickAnimal_ShouldNotAddToCollection()
    {
        var animal = new Rabbit("Кролик", 2, 7);
        _clinicMock.Setup(x => x.CanAcceptAnimal(animal)).Returns(false);

        var result = _zoo.AddAnimal(animal);

        Assert.False(result);
        Assert.Empty(_zoo.Animals);
    }

    [Fact]
    public void AddAnimal_NullAnimal_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => _zoo.AddAnimal(null!));
    }

    [Fact]
    public void AddThing_ValidThing_ShouldAddToCollection()
    {
        var thing = new Computer("Компьютер");

        _zoo.AddThing(thing);

        Assert.Single(_zoo.Things);
        Assert.Contains(thing, _zoo.Things);
    }

    [Fact]
    public void AddThing_NullThing_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => _zoo.AddThing(null!));
    }

    [Fact]
    public void PrintFoodReport_ShouldCallInventoryService()
    {
        _zoo.Animals.Add(new Rabbit("Кролик", 2, 7));

        _zoo.PrintFoodReport();

        _inventoryServiceMock.Verify(x => x.PrintFoodReport(_zoo.Animals), Times.Once);
    }

    [Fact]
    public void PrintContactZooAnimals_ShouldCallInventoryService()
    {
        _zoo.Animals.Add(new Rabbit("Кролик", 2, 7));

        _zoo.PrintContactZooAnimals();

        _inventoryServiceMock.Verify(x => x.PrintContactZooAnimals(_zoo.Animals), Times.Once);
    }

    [Fact]
    public void PrintInventoryReport_ShouldCallInventoryService()
    {
        _zoo.Animals.Add(new Rabbit("Кролик", 2, 7));
        _zoo.Things.Add(new Computer("Компьютер"));

        _zoo.PrintInventoryReport();

        _inventoryServiceMock.Verify(x => x.PrintInventoryReport(_zoo.Animals, _zoo.Things, "Тестовый зоопарк"), Times.Once);
    }

    [Fact]
    public void Zoo_InitialState_ShouldBeEmpty()
    {
        Assert.Empty(_zoo.Animals);
        Assert.Empty(_zoo.Things);
        Assert.Equal("Тестовый зоопарк", _zoo.Name);
    }

    [Fact]
    public void Zoo_Constructor_NullClinic_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => new Zoo(null!, _inventoryServiceMock.Object));
    }

    [Fact]
    public void Zoo_Constructor_NullInventoryService_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => new Zoo(_clinicMock.Object, null!));
    }
}
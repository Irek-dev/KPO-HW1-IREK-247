using ZOO;

public class Zoo
{
    private readonly IVeterinaryClinic _vetClinic;
    private readonly IInventoryService _inventoryService;
    
    public readonly List<Animal> Animals = new();
    public readonly List<Thing> Things = new();
    public string Name { get; set; }
    
    public Zoo(IVeterinaryClinic clinic, IInventoryService inventoryService, string name = "Московский Зоопарк")
    {
        _vetClinic = clinic ?? throw new ArgumentNullException(nameof(clinic));
        _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        Name = name;
    }

    public bool AddAnimal(Animal animal)
    {
        if (animal == null)
            throw new ArgumentNullException(nameof(animal));
            
        if (_vetClinic.CanAcceptAnimal(animal))
        {
            Animals.Add(animal);
            return true;
        }
        return false;  
    }

    public void AddThing(Thing thing)
    {
        if (thing == null)
            throw new ArgumentNullException(nameof(thing));
            
        Things.Add(thing);
    }
    
    public void PrintFoodReport() => _inventoryService.PrintFoodReport(Animals);
    public void PrintContactZooAnimals() => _inventoryService.PrintContactZooAnimals(Animals);
    public void PrintInventoryReport() => _inventoryService.PrintInventoryReport(Animals, Things, Name);
}
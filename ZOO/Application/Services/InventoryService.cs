using ZOO;

public class InventoryService : IInventoryService
{
    public void PrintInventoryReport(List<Animal> animals, List<Thing> things, string zooName)
    {
        Console.WriteLine($"ИНВЕНТАРИЗАЦИЯ ЗООПАРКА '{zooName}'");
        Console.WriteLine($"Животные: {animals.Count} шт.");
        foreach (var animal in animals)
        {
            Console.WriteLine($"- {animal.Name} (инвентарный № {animal.Number})");
        }
        
        Console.WriteLine($"Вещи: {things.Count} шт.");
        foreach (var thing in things)
        {
            Console.WriteLine($"- {thing.Name} (инвентарный № {thing.Number})");
        }
    }

    public void PrintFoodReport(List<Animal> animals)
    {
        int totalFood = animals.Sum(a => a.Food);
        Console.WriteLine($"Всего еды в сутки: {totalFood} кг");
    }

    public void PrintContactZooAnimals(List<Animal> animals)
    {
        var contactAnimals = animals.OfType<Herbo>().Where(h => h.Kindness > 5).ToList();
        
        if (contactAnimals.Any())
        {
            Console.WriteLine("Животные для контактного зоопарка:");
            foreach (var animal in contactAnimals)
            {
                Console.WriteLine($"- {animal.Name} (доброта: {animal.Kindness}/10)");
            }
        }
        else
        {
            Console.WriteLine("Нет животных для контактного зоопарка");
        }
    }
}
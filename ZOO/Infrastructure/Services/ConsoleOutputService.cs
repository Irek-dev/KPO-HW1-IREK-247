namespace ZOO;

public class ConsoleOutputService : IOutputService
{
    public void ShowMessage(string message) => Console.WriteLine(message);
    
    public void ShowAnimalCreated(Animal animal)
    {
        Console.WriteLine($"Создано животное: {animal.Name} (№{animal.Number}, тип: {animal.Type}, еда: {animal.Food}кг/день)");
    }
    
    public void ShowHerbivoreCreated(Herbo herbo)
    {
        string contactStatus = herbo.Kindness > 5 ? "контактный" : "не контактный";
        Console.WriteLine($"Создано травоядное: {herbo.Name} (доброта: {herbo.Kindness}/10 - {contactStatus})");
    }
    
    public void ShowThingCreated(Thing thing)
    {
        Console.WriteLine($"Создана вещь: {thing.Name} (№{thing.Number})");
    }
    
    public void ShowWarning(string warning) => Console.WriteLine($"Предупреждение: {warning}");
    
    public void ShowError(string error) => Console.WriteLine($"Ошибка: {error}");
}
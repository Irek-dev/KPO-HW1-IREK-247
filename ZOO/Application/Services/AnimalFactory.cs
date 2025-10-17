namespace ZOO;


public class AnimalFactory
{
    private readonly IOutputService _outputService;
    
    public AnimalFactory(IOutputService outputService)
    {
        _outputService = outputService;
    }
    
    public Animal? CreateAnimal(string? typeChoice)
    {
        Console.Write("Введите имя животного: ");
        var name = Console.ReadLine();
    
        Console.Write("Введите количество еды (кг/день): ");
        if (!int.TryParse(Console.ReadLine(), out int food) || food <= 0)
        {
            _outputService.ShowError("Неверное количество еды");
            return null;
        }

        Animal? animal = null;
    
        switch (typeChoice)
        {
            case "1":
                animal = CreateMonkey(name, food);
                break;
            case "2":
                animal = CreateRabbit(name, food);
                break;
            case "3":
                animal = CreateTiger(name, food);
                break;
            case "4":
                animal = CreateWolf(name, food);
                break;
        }
    
        if (animal != null)
        {
            if (animal is Herbo herbo)
                _outputService.ShowHerbivoreCreated(herbo);
            else
                _outputService.ShowAnimalCreated(animal);
        }
    
        return animal;
    }
    
    private Monkey CreateMonkey(string? name, int food)
    {
        Console.Write("Введите уровень доброты обезьяны (1-10): ");
        if (!int.TryParse(Console.ReadLine(), out int kindness) || kindness < 1 || kindness > 10)
        {
            kindness = 5;
        }
        return new Monkey(name ?? "Неизвестная обезьяна", food, kindness);
    }
    
    private Rabbit CreateRabbit(string? name, int food)
    {
        Console.Write("Введите уровень доброты кролика (1-10): ");
        if (!int.TryParse(Console.ReadLine(), out int kindness) || kindness < 1 || kindness > 10)
        {
            kindness = 5;
        }
        return new Rabbit(name ?? "Неизвестный кролик", food, kindness);
    }
    
    private Tiger CreateTiger(string? name, int food)
    {
        return new Tiger(name ?? "Неизвестный тигр", food);
    }
    
    private Wolf CreateWolf(string? name, int food)
    {
        return new Wolf(name ?? "Неизвестный волк", food);
    }
}
using ZOO;

public class MainMenu
{
    private readonly Zoo _zoo;
    private readonly AnimalFactory _animalFactory;
    private readonly ThingFactory _thingFactory;
    
    public MainMenu(Zoo zoo, AnimalFactory animalFactory, ThingFactory thingFactory)
    {
        _zoo = zoo;
        _animalFactory = animalFactory;
        _thingFactory = thingFactory;
    }
    
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            DisplayHeader();
            DisplayMenu();
            
            var choice = Console.ReadLine();
            Console.WriteLine();
            
            ProcessMenuChoice(choice);
            
            if (choice == "0") return;
            
            Console.WriteLine("\n Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
    
    private void DisplayHeader()
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("      МОСКОВСКИЙ ЗООПАРК            ");
        Console.WriteLine("=========================================");
        Console.WriteLine($"Зоопарк: {_zoo.Name}");
        Console.WriteLine($"Животных: {_zoo.Animals.Count} | Вещей: {_zoo.Things.Count}");
        Console.WriteLine("=========================================\n");
    }
    
    private void DisplayMenu()
    {
        Console.WriteLine("ГЛАВНОЕ МЕНЮ:");
        Console.WriteLine("1.Добавить животное");
        Console.WriteLine("1.Добавить животное");
        Console.WriteLine("2.Добавить вещь");
        Console.WriteLine("3.Отчет по расходу еды");
        Console.WriteLine("4.Животные для контактного зоопарка");
        Console.WriteLine("5.Инвентаризация");
        Console.WriteLine("6.Статистика");
        Console.WriteLine("0.Выход");
        Console.Write("\n Выберите действие: ");
    }
    
    private void ProcessMenuChoice(string? choice)
    {
        switch (choice)
        {
            case "1":
                ExecuteAddAnimal();
                break;
            case "2":
                ExecuteAddThing();
                break;
            case "3":
                ExecuteFoodReport();
                break;
            case "4":
                ExecuteContactZoo();
                break;
            case "5":
                ExecuteInventoryReport();
                break;
            case "6":
                ExecuteStatistics();
                break;
            case "0":
                ExecuteExit();
                break;
            default:
                ExecuteInvalidChoice();
                break;
        }
    }
    
    private void ExecuteAddAnimal()
    {
        Console.WriteLine("ДОБАВЛЕНИЕ ЖИВОТНОГО");
        Console.WriteLine("======================");
        
        Console.WriteLine("Выберите тип животного:");
        Console.WriteLine("1. Обезьяна (Monkey)");
        Console.WriteLine("2. Кролик (Rabbit)");
        Console.WriteLine("3. Тигр (Tiger)");
        Console.WriteLine("4. Волк (Wolf)");
        Console.Write("Ваш выбор: ");
        
        var typeChoice = Console.ReadLine();
        var animal = _animalFactory.CreateAnimal(typeChoice);
        
        if (animal != null)
        {
            if (_zoo.AddAnimal(animal))
            {
                Console.WriteLine($"Животное {animal.Name} добавлено в зоопарк");
            }
            else
            {
                Console.WriteLine($"Животное {animal.Name} не прошло проверку здоровья");
            }
        }
    }
    
    private void ExecuteAddThing()
    {
        Console.WriteLine("ДОБАВЛЕНИЕ ВЕЩИ");
        Console.WriteLine("==================");
        
        Console.WriteLine("Выберите тип вещи:");
        Console.WriteLine("1.Компьютер");
        Console.WriteLine("2.Стол");
        Console.Write("Ваш выбор: ");
        
        var typeChoice = Console.ReadLine();
        var thing = _thingFactory.CreateThing(typeChoice);
        
        if (thing != null)
        {
            _zoo.AddThing(thing);
        }
        else
        {
            Console.WriteLine("Неверный выбор типа вещи.");
        }
    }
    
    private void ExecuteFoodReport()
    {
        Console.WriteLine("ОТЧЕТ ПО РАСХОДУ ЕДЫ");
        Console.WriteLine("=======================");
        _zoo.PrintFoodReport();
    }
    
    private void ExecuteContactZoo()
    {
        Console.WriteLine("ЖИВОТНЫЕ ДЛЯ КОНТАКТНОГО ЗООПАРКА");
        Console.WriteLine("===================================");
        _zoo.PrintContactZooAnimals();
    }
    
    private void ExecuteInventoryReport()
    {
        Console.WriteLine("ИНВЕНТАРИЗАЦИЯ");
        Console.WriteLine("=================");
        _zoo.PrintInventoryReport();
    }
    
    private void ExecuteStatistics()
    {
        Console.WriteLine("СТАТИСТИКА ЗООПАРКА");
        Console.WriteLine("======================");
        Console.WriteLine($"Название: {_zoo.Name}");
        Console.WriteLine($"Всего животных: {_zoo.Animals.Count}");
        Console.WriteLine($"Всего вещей: {_zoo.Things.Count}");
        
        var herbivores = _zoo.Animals.OfType<Herbo>().Count();
        var predators = _zoo.Animals.OfType<Predator>().Count();
        Console.WriteLine($"Травоядных: {herbivores}");
        Console.WriteLine($"Хищников: {predators}");
        
        var contactAnimals = _zoo.Animals.OfType<Herbo>().Count(h => h.Kindness > 5);
        Console.WriteLine($"Животных для контактного зоопарка: {contactAnimals}");
        
        var totalFood = _zoo.Animals.Sum(a => a.Food);
        Console.WriteLine($"Общий расход еды: {totalFood} кг/день");
    }
    
    private void ExecuteExit()
    {
        Console.WriteLine("До свидания! Спасибо за использование системы зоопарка!");
    }
    
    private void ExecuteInvalidChoice()
    {
        Console.WriteLine("Неверный выбор. Пожалуйста, выберите действие из меню.");
    }
}
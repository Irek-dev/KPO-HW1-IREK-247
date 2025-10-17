namespace ZOO;

public class ThingFactory
{
    public Thing? CreateThing(string? typeChoice)
    {
        Console.Write("Введите название вещи: ");
        var name = Console.ReadLine();

        return typeChoice switch
        {
            "1" => new Computer(name ?? "Неизвестный компьютер"),
            "2" => new Table(name ?? "Неизвестный стол"),
            _ => null
        };
    }
}
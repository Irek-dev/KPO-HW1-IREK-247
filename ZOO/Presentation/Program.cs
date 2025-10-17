using Microsoft.Extensions.DependencyInjection;
using ZOO;

class Program
{
    static void Main(string[] args)
    {
        var serviceProvider = DIConfiguration.ConfigureServices();
        
        var zoo = serviceProvider.GetService<Zoo>();
        var animalFactory = serviceProvider.GetService<AnimalFactory>();
        var thingFactory = serviceProvider.GetService<ThingFactory>();
        
        if (zoo == null || animalFactory == null || thingFactory == null)
        {
            Console.WriteLine("Ошибка инициализации приложения");
            return;
        }

        var mainMenu = new MainMenu(zoo, animalFactory, thingFactory);
        mainMenu.Run();
    }
}
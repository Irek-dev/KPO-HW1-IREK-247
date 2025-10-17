using Microsoft.Extensions.DependencyInjection;

namespace ZOO;

public static class DIConfiguration
{
    public static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();
        
        services.AddTransient<IOutputService, ConsoleOutputService>();
        services.AddTransient<IVeterinaryClinic, VeterinaryClinic>();
        services.AddTransient<IInventoryService, InventoryService>();
        services.AddTransient<Zoo>();
        services.AddTransient<AnimalFactory>();
        services.AddTransient<ThingFactory>();
        
        return services.BuildServiceProvider();
    }
}
namespace ZOO;

public interface IInventoryService
{
    void PrintInventoryReport(List<Animal> animals, List<Thing> things, string zooName);
    void PrintFoodReport(List<Animal> animals);
    void PrintContactZooAnimals(List<Animal> animals);
}
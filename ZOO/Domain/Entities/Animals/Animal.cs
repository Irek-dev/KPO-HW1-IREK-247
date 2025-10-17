using ZOO;

public abstract class Animal : IAlive, IInventory
{
    public int Number { get; }
    public string Name { get; }
    public AnimalType Type { get; }
    public int Food { get; }
    public bool Health { get; private set; }

    protected Animal(string name, int food, AnimalType type)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя животного обязательно");
        }

        if (food < 0)
        {
            throw new ArgumentException("Количество еды не может быть отрицательным");
        }

        Name = name;
        Food = food;
        Type = type;
        Number = GenerateInventoryNumber();
        Health = true;
    }
    
    public void MarkAsHealthy() => Health = true;
    
    public void MarkAsSick() => Health = false;
    
    private static int _lastNumber = 1000;
    private int GenerateInventoryNumber() => ++_lastNumber;
}
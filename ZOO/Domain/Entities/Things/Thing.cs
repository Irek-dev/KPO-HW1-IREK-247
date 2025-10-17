using ZOO;

public abstract class Thing : IInventory
{
    public int Number { get; }
    public string Name { get; }

    protected Thing(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название вещи обязательно");
        }
        
        Name = name;
        Number = GenerateInventoryNumber();
    }
    
    private static int _lastNumber = 1000;
    private int GenerateInventoryNumber() => ++_lastNumber;
}
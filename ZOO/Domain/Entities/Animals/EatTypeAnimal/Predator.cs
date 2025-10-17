namespace ZOO;

public abstract class Predator : Animal
{
    protected Predator(string name, int food, AnimalType type) 
        : base(name, food, type)
    {
        
    }
}
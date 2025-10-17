using ZOO;

public abstract class Herbo : Animal
{
    public int Kindness { get; }

    protected Herbo(string name, int food, AnimalType type, int kindness) : base(name, food, type)
    {
        if (kindness < 0 || kindness > 10)
        {
            Kindness = Math.Clamp(kindness, 0, 10);
        }
        else
        {
            Kindness = kindness;
        }
    }
}
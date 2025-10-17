using ZOO;

public class VeterinaryClinic : IVeterinaryClinic
{
    public bool CanAcceptAnimal(Animal animal)
    {
        if (animal == null) throw new ArgumentNullException(nameof(animal));
        return animal.Health;
    }
}
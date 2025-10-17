namespace ZOO;

public interface IOutputService
{
    void ShowMessage(string message);
    void ShowAnimalCreated(Animal animal);
    void ShowHerbivoreCreated(Herbo herbo);
    void ShowThingCreated(Thing thing);
    void ShowWarning(string warning);
    void ShowError(string error);
}
namespace SaladLab6.Data;

public interface ISaladRepository
{
    SaladStorageData Load();
    void Save(SaladStorageData data);
}

namespace DustInTheWind.DoxDb;

public interface IPersisterFactory
{
    IEntityPersister<T> CreatePersister<T>(Type persisterType);
}

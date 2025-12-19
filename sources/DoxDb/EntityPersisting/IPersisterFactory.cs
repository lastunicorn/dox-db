namespace DustInTheWind.DoxDb.EntityPersisting;

public interface IPersisterFactory
{
    IEntityPersister<T> CreatePersister<T>(Type persisterType);
}

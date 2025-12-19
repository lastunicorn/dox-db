using DustInTheWind.DoxDb.EntityPersisting;

namespace DustInTheWind.DoxDb;

internal class DefaultPersisterFactory : IPersisterFactory
{
    public IEntityPersister<T> CreatePersister<T>(Type persisterType)
    {
        return Activator.CreateInstance(persisterType) as IEntityPersister<T>;
    }
}

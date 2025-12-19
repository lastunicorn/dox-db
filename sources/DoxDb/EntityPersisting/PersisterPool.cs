namespace DustInTheWind.DoxDb.EntityPersisting;

public class PersisterPool
{
    private readonly Dictionary<Type, Type> persisterTypes = [];
    private readonly Dictionary<Type, object> persisters = [];
    private readonly IPersisterFactory persisterFactory;

    public PersisterPool(IPersisterFactory persisterFactory)
    {
        this.persisterFactory = persisterFactory ?? throw new ArgumentNullException(nameof(persisterFactory));
    }

    public void Add<TPersister>()
    {
        Add(typeof(TPersister));
    }

    public void Add(Type persisterType)
    {
        ArgumentNullException.ThrowIfNull(persisterType);

        Type entityPersisterInterface = persisterType.GetInterfaces()
            .FirstOrDefault(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEntityPersister<>));

        if (entityPersisterInterface == null)
            throw new NotEntityPersisterException(persisterType);

        Type entityType = entityPersisterInterface.GetGenericArguments()[0];

        persisterTypes.Add(entityType, persisterType);
    }

    public Type GetPersisterTypeFor(Type entityType)
    {
        bool success = persisterTypes.TryGetValue(entityType, out Type persisterType);

        return success
            ? persisterType
            : null;
    }

    public IEntityPersister<T> GetPersisterInstance<T>()
    {
        Type entityType = typeof(T);

        lock (persisters)
        {
            if (persisters.TryGetValue(entityType, out object cachedPersister))
                return (IEntityPersister<T>)cachedPersister;

            Type persisterType = GetPersisterTypeFor(entityType);

            if (persisterType == null)
                persisterType = typeof(JsonPersister<T>);

            IEntityPersister<T> persister = persisterFactory.CreatePersister<T>(persisterType);

            if (persister == null)
                throw new EntityPersisterCreateException(typeof(T));

            persisters[entityType] = persister;

            return persister;
        }
    }
}

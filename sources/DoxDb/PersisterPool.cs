namespace DustInTheWind.DoxDb;

public class PersisterPool
{
    private readonly Dictionary<Type, Type> persisters = [];
    private readonly Dictionary<Type, object> persisterCache = [];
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

        persisters.Add(entityType, persisterType);
    }

    public Type GetPersisterFor(Type entityType)
    {
        bool success = persisters.TryGetValue(entityType, out Type persisterType);

        return success
            ? persisterType
            : null;
    }

    public IEntityPersister<T> GetPersisterInstance<T>()
    {
        Type entityType = typeof(T);

        if (persisterCache.TryGetValue(entityType, out object cachedPersister))
            return (IEntityPersister<T>)cachedPersister;

        Type persisterType = GetPersisterFor(entityType);

        if (persisterType == null)
            persisterType = typeof(JsonPersister<T>);

        IEntityPersister<T> persister = persisterFactory.CreatePersister<T>(persisterType);

        if (persister == null)
            throw new EntityPersisterCreateException(typeof(T));

        persisterCache[entityType] = persister;

        return persister;
    }
}

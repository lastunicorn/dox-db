namespace DustInTheWind.DoxDb;

public class PersisterCollection
{
    private readonly Dictionary<Type, Type> persisters = [];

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
}

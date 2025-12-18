namespace DustInTheWind.DoxDb;

public class DoxDatabase
{
    private readonly string rootPath;

    private readonly Dictionary<Type, Type> persisters = [];

    public List<DoxDocument> Documents { get; } = [];

    public DoxDatabase(string rootPath)
    {
        this.rootPath = rootPath ?? throw new ArgumentNullException(nameof(rootPath));
    }

    protected void AddPersister<TPersister>()
    {
        AddPersister(typeof(TPersister));
    }

    protected void AddPersister(Type persisterType)
    {
        ArgumentNullException.ThrowIfNull(persisterType);

        Type entityPersisterInterface = persisterType.GetInterfaces()
            .FirstOrDefault(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEntityPersister<>));

        if (entityPersisterInterface == null)
            throw new ArgumentException("The provided type is not an IEntityPersister<>.", nameof(persisterType));

        Type entityType = entityPersisterInterface.GetGenericArguments()[0];

        persisters.Add(entityType, persisterType);
    }

    protected IEntityPersister<T> InstantiatePersister<T>()
    {
        bool persisterTypeFound = persisters.TryGetValue(typeof(T), out Type persisterType);

        if (!persisterTypeFound)
            persisterType = typeof(JsonPersister<T>);

        IEntityPersister<T> persister = Activator.CreateInstance(persisterType) as IEntityPersister<T>;

        if (persister == null)
            throw new InvalidOperationException($"Could not create an instance of persister type '{persisterType.FullName}' for entity type '{typeof(T).FullName}'.");

        return persister;
    }

    public void Open()
    {
        StorageCrawler storageCrawler = new(rootPath);
        storageCrawler.Run();
        Documents.AddRange(storageCrawler.Documents);
    }

    public IEnumerable<T> GetAll<T>()
    {
        foreach (DoxDocument doxDocument in Documents)
        {
            IEnumerable<T> childEntities = ToEntities<T>(doxDocument);

            foreach (T childEntity in childEntities)
                yield return childEntity;
        }
    }

    private IEnumerable<T> ToEntities<T>(DoxDocument doxDocument)
    {
        if (doxDocument.IsOfType<T>())
        {
            IEntityPersister<T> persister = InstantiatePersister<T>();

            T entity = persister.ReadEntity(doxDocument);
            yield return entity;
        }

        foreach (DoxDocument childDocument in doxDocument.Children)
        {
            IEnumerable<T> childEntities = ToEntities<T>(childDocument);

            foreach (T childEntity in childEntities)
                yield return childEntity;
        }
    }
}

namespace DustInTheWind.DoxDb;

public class DoxDatabase
{
    private readonly string rootPath;

    protected PersisterCollection Persisters { get; } = new();

    public List<DoxDocument> Documents { get; } = [];

    public DoxDatabase(string rootPath)
    {
        this.rootPath = rootPath ?? throw new ArgumentNullException(nameof(rootPath));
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

    private IEntityPersister<T> InstantiatePersister<T>()
    {
        Type persisterType = Persisters.GetPersisterFor(typeof(T));

        if (persisterType == null)
            persisterType = typeof(JsonPersister<T>);

        IEntityPersister<T> persister = Activator.CreateInstance(persisterType) as IEntityPersister<T>;

        if (persister == null)
            throw new EntityPersisterCreateException(typeof(T));

        return persister;
    }
}
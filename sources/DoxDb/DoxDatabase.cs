namespace DustInTheWind.DoxDb;

public class DoxDatabase
{
    private readonly string rootPath;
    private bool isLoaded;

    protected PersisterPool Persisters { get; }

    public List<DoxDocument> Documents { get; } = [];

    public DoxDatabase(string rootPath)
    {
        this.rootPath = rootPath ?? throw new ArgumentNullException(nameof(rootPath));

        IPersisterFactory persisterFactory = new DefaultPersisterFactory();
        Persisters = new PersisterPool(persisterFactory);
    }

    public DoxDatabase(DoxDatabaseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        rootPath = options.RootPath ?? throw new ArgumentNullException(nameof(options.RootPath));

        IPersisterFactory persisterFactory = options.PersisterFactory ?? new DefaultPersisterFactory();
        Persisters = new PersisterPool(persisterFactory);
    }

    public void Load()
    {
        StorageCrawler storageCrawler = new(rootPath);
        storageCrawler.Run();

        Documents.AddRange(storageCrawler.Documents);
    }

    public IEnumerable<T> GetAll<T>()
    {
        if (!isLoaded)
            Load();

        return Documents
            .Where(x => x.IsOfType<T>())
            .Select(ToEntity<T>);
    }

    private T ToEntity<T>(DoxDocument doxDocument)
    {
        IEntityPersister<T> persister = Persisters.GetPersisterInstance<T>();
        return persister.ReadEntity(doxDocument);
    }
}
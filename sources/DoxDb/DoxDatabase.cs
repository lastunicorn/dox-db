using System.Reflection;
using DustInTheWind.DoxDb.EntityPersisting;
using DustInTheWind.DoxDb.EntityTracking;

namespace DustInTheWind.DoxDb;

public class DoxDatabase
{
    private readonly string rootPath;
    private readonly TrackerPool trackers = new();
    private readonly List<DoxDocument> documents = [];

    public bool IsOpened { get; private set; }

    protected PersisterPool Persisters { get; }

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

    public void Open()
    {
        StorageCrawler storageCrawler = new(rootPath);
        storageCrawler.Run();

        documents.AddRange(storageCrawler.Documents);

        IsOpened = true;
    }

    public IEnumerable<TEntity> Get<TEntity>()
        where TEntity : class
    {
        if (!IsOpened)
            Open();

        return documents
            .Where(x => x.IsOfType<TEntity>())
            .Select(ToEntity<TEntity>);
    }

    public IEnumerable<TEntity> Get<TEntity, TParent>(TParent parentEntity)
        where TEntity : class
        where TParent : class
    {
        ArgumentNullException.ThrowIfNull(parentEntity);

        if (!IsOpened)
            Open();

        DoxDocument parentDocument = trackers.FindDocumentFor(parentEntity);

        if (parentDocument == null)
            throw new InvalidOperationException("The parent entity is not tracked in the database.");

        return parentDocument.Children
            .Where(x => x.IsOfType<TEntity>())
            .Select(ToEntity<TEntity>);
    }

    private T ToEntity<T>(DoxDocument doxDocument)
        where T : class
    {
        IEntityPersister<T> persister = Persisters.GetPersisterInstance<T>();
        T entity = persister.Read(doxDocument);

        Tracker<T> tracker = trackers.GetOrCreateTracker<T>();
        tracker.TrackEntity(entity, doxDocument);

        return entity;
    }

    public bool Delete<TEntity>(TEntity entity)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (!IsOpened)
            Open();

        return trackers.MarkAsDeleted(entity);
    }

    public void Add<TEntity>(TEntity entity, string name)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(name);

        if (!IsOpened)
            Open();

        string enntityType = entity.GetType().Name.ToLower();
        DoxDocument doxDocument = new(enntityType, name, rootPath);

        trackers.MarkAsAdded(entity, doxDocument);
    }

    public void Add<TEntity, TParent>(TEntity entity, string name, TParent parent)
        where TEntity : class
        where TParent : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(parent);

        if (!IsOpened)
            Open();

        DoxDocument parentDocument = trackers.FindDocumentFor(parent);

        if (parentDocument == null)
            throw new InvalidOperationException("The parent entity is not tracked in the database.");

        string documentType = entity.GetType().Name.ToLower();
        string parentDocumentPath = parentDocument.FullPath ?? throw new InvalidOperationException("Parent document has no path.");

        DoxDocument doxDocument = new(documentType, name, parentDocumentPath);
        parentDocument.Children.Add(doxDocument);

        trackers.MarkAsAdded(entity, doxDocument);
    }

    public async Task<IReadOnlyList<string>> CommitChangesAsync(CancellationToken cancellationToken = default)
    {
        if (!IsOpened)
            Open();

        List<string> warnings = [];

        foreach (KeyValuePair<Type, object> trackerEntry in trackers.GetAll())
        {
            Type entityType = trackerEntry.Key;
            object tracker = trackerEntry.Value;

            await PersistChangesForTrackerAsync(tracker, entityType, warnings, cancellationToken);

            MethodInfo acceptChangesMethod = tracker.GetType().GetMethod("AcceptChanges");
            acceptChangesMethod?.Invoke(tracker, null);
        }

        return warnings;
    }

    private Task PersistChangesForTrackerAsync(object tracker, Type entityType, List<string> warnings, CancellationToken cancellationToken)
    {
        MethodInfo method = typeof(DoxDatabase)
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
            .First(x => x.Name == nameof(PersistChangesForTrackerInternalAsync) && x.IsGenericMethod);

        MethodInfo genericMethod = method.MakeGenericMethod(entityType);
        return (Task)genericMethod.Invoke(this, [tracker, warnings, cancellationToken]);
    }

    private async Task PersistChangesForTrackerInternalAsync<TEntity>(Tracker<TEntity> tracker, List<string> warnings, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        IEntityPersister<TEntity> entityPersister = Persisters.GetPersisterInstance<TEntity>();

        foreach (ChangeEntry<TEntity> changeEntry in tracker.GetChanges())
        {
            cancellationToken.ThrowIfCancellationRequested();

            switch (changeEntry.State)
            {
                case EntityState.Added:
                    {
                        DoxDocument doxDocument = changeEntry.DoxDocument;
                        entityPersister.Write(changeEntry.Entity, doxDocument);
                        break;
                    }

                case EntityState.Modified:
                    {
                        DoxDocument doxDocument = changeEntry.DoxDocument;
                        entityPersister.Write(changeEntry.Entity, doxDocument);
                        break;
                    }

                case EntityState.Deleted:
                    {
                        DoxDocument doxDocument = changeEntry.DoxDocument;
                        entityPersister.Delete(doxDocument);
                        break;
                    }

                case EntityState.Unchanged:
                    break;

                default:
                    warnings.Add($"Unknown entity state '{changeEntry.State}' for entity of type '{typeof(TEntity).FullName}'.");
                    break;
            }
        }
    }
}
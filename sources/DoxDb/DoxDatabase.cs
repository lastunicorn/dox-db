using System.Reflection;
using DustInTheWind.DoxDb.EntityPersisting;
using DustInTheWind.DoxDb.EntityTracking;

namespace DustInTheWind.DoxDb;

public class DoxDatabase
{
    private readonly string rootPath;
    private readonly TrackerPool trackers = new();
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

        isLoaded = true;
    }

    public IEnumerable<TEntity> Get<TEntity>()
        where TEntity : class
    {
        if (!isLoaded)
            Load();

        return Documents
            .Where(x => x.IsOfType<TEntity>())
            .Select(ToEntity<TEntity>);
    }

    public IEnumerable<TEntity> Get<TEntity, TParent>(TParent parentEntity)
        where TEntity : class
        where TParent : class
    {
        if (!isLoaded)
            Load();

        if (parentEntity == null)
            throw new ArgumentNullException(nameof(parentEntity));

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

        return trackers.MarkAsDeleted(entity);
    }

    public void Add<TEntity>(TEntity entity, string name)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(name);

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

        DoxDocument parentDocument = trackers.FindDocumentFor(parent);

        if (parentDocument == null)
            throw new InvalidOperationException("The parent entity is not tracked in the database.");

        string documentType = entity.GetType().Name.ToLower();
        string parentDocumentPath = parentDocument.FullPath ?? throw new InvalidOperationException("Parent document has no path.");

        DoxDocument doxDocument = new(documentType, name, parentDocumentPath);
        parentDocument.Children.Add(doxDocument);

        trackers.MarkAsAdded(entity, doxDocument);
    }

    /// <summary>
    /// Commits changes for all ObservableEntityCollection properties using reflection.
    /// Automatically discovers all collection properties and persists their changes to storage.
    /// Also persists changes for entities tracked at the database level via GetAll.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>A task representing the async operation.</returns>
    public async Task CommitChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (KeyValuePair<Type, object> trackerEntry in trackers.GetAll())
        {
            Type entityType = trackerEntry.Key;
            object tracker = trackerEntry.Value;

            await PersistChangesForTrackerAsync(tracker, entityType, cancellationToken);

            // Accept changes to update the baseline snapshots
            MethodInfo acceptChangesMethod = tracker.GetType().GetMethod("AcceptChanges");
            acceptChangesMethod?.Invoke(tracker, null);
        }
    }

    /// <summary>
    /// Persists changes for entities tracked by a SnapshotChangeTracker at the database level.
    /// </summary>
    /// <param name="tracker">The change tracker containing entities to persist.</param>
    /// <param name="entityType">The type of entities in the tracker.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>A task representing the async operation.</returns>
    private Task PersistChangesForTrackerAsync(object tracker, Type entityType, CancellationToken cancellationToken)
    {
        MethodInfo method = typeof(DoxDatabase)
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
            .First(x => x.Name == nameof(PersistChangesForTrackerInternalAsync) && x.IsGenericMethod);

        MethodInfo genericMethod = method.MakeGenericMethod(entityType);
        return (Task)genericMethod.Invoke(this, [tracker, cancellationToken]);
    }

    /// <summary>
    /// Persists changes for entities in a SnapshotChangeTracker by processing all tracked changes.
    /// Handles Added, Modified, and Deleted entity states by calling the appropriate persister methods.
    /// </summary>
    /// <typeparam name="TEntity">The type of entities in the tracker, must be a class.</typeparam>
    /// <param name="tracker">The change tracker containing entities to persist.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>A task representing the async operation.</returns>
    private async Task PersistChangesForTrackerInternalAsync<TEntity>(Tracker<TEntity> tracker, CancellationToken cancellationToken = default)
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
            }
        }
    }
}
using System.Reflection;
using DustInTheWind.DoxDb.EntityPersisting;
using DustInTheWind.DoxDb.EntityTracking;

namespace DustInTheWind.DoxDb;

public class DoxDatabase
{
    private readonly string rootPath;
    private bool isLoaded;
    private readonly Dictionary<Type, object> changeTrackers = [];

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

    public IEnumerable<T> GetAll<T>()
        where T : class
    {
        if (!isLoaded)
            Load();

        return Documents
            .Where(x => x.IsOfType<T>())
            .Select(ToEntity<T>);
    }

    private T ToEntity<T>(DoxDocument doxDocument)
        where T : class
    {
        IEntityPersister<T> persister = Persisters.GetPersisterInstance<T>();
        T entity = persister.ReadEntity(doxDocument);

        ChangeTracker<T> changeTracker = GetOrCreateChangeTracker<T>();
        changeTracker.TrackEntity(entity, doxDocument);

        return entity;
    }

    private ChangeTracker<T> GetOrCreateChangeTracker<T>()
        where T : class
    {
        Type entityType = typeof(T);

        if (!changeTrackers.TryGetValue(entityType, out object tracker))
        {
            tracker = new ChangeTracker<T>();
            changeTrackers[entityType] = tracker;
        }

        return (ChangeTracker<T>)tracker;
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
        // First, commit changes for ObservableEntityCollection properties
        IEnumerable<PropertyInfo> properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => x.PropertyType.IsGenericType && x.PropertyType.GetGenericTypeDefinition() == typeof(ObservableEntityCollection<>));

        foreach (PropertyInfo property in properties)
        {
            Type entityType = property.PropertyType.GetGenericArguments()[0];
            object collection = property.GetValue(this);

            if (collection != null)
            {
                await PersistChangesForCollectionAsync(collection, entityType, cancellationToken);

                MethodInfo commitChangesMethod = property.PropertyType.GetMethod("CommitChanges");
                commitChangesMethod?.Invoke(collection, null);
            }
        }

        // Then, commit changes for entities tracked directly at the database level
        foreach (KeyValuePair<Type, object> trackerEntry in changeTrackers)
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
    /// Persists changes for a specific collection using reflection to call the appropriate generic method.
    /// This method dynamically invokes PersistChangesForCollectionAsync with the correct entity type.
    /// </summary>
    /// <param name="collection">The collection to persist changes for.</param>
    /// <param name="entityType">The type of entities in the collection.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>A task representing the async operation.</returns>
    private Task PersistChangesForCollectionAsync(object collection, Type entityType, CancellationToken cancellationToken)
    {
        MethodInfo method = typeof(DoxDatabase).GetMethod(nameof(PersistChangesForCollectionInternalAsync), BindingFlags.NonPublic | BindingFlags.Instance);
        MethodInfo genericMethod = method.MakeGenericMethod(entityType);

        return (Task)genericMethod.Invoke(this, new object[] { collection, cancellationToken });
    }

    /// <summary>
    /// Persists changes for a specific ObservableEntityCollection by processing all tracked changes.
    /// Handles Added, Modified, and Deleted entity states by calling the appropriate persister methods.
    /// </summary>
    /// <typeparam name="TEntity">The type of entities in the collection, must implement IEntity.</typeparam>
    /// <param name="collection">The collection containing entities to persist.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>A task representing the async operation.</returns>
    /// <remarks>
    /// This method is called using Reflection to persist changes for a specific ObservableEntityCollection.
    /// </remarks>
    private async Task PersistChangesForCollectionInternalAsync<TEntity>(ObservableEntityCollection<TEntity> collection, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        IEntityPersister<TEntity> entityPersister = Persisters.GetPersisterInstance<TEntity>();

        foreach (ChangeEntry<TEntity> change in collection.GetChanges())
        {
            cancellationToken.ThrowIfCancellationRequested();

            // todo: implement persisting changes

            //switch (change.State)
            //{
            //    case EntityState.Added:
            //        await entityPersister.PersistAddedAsync(change.Entity, cancellationToken);
            //        break;

            //    case EntityState.Modified:
            //        await entityPersister.PersistModifiedAsync(change.Entity, cancellationToken);
            //        break;

            //    case EntityState.Deleted:
            //        await entityPersister.PersistDeletedAsync(change.Entity, cancellationToken);
            //        break;
            //}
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
    private async Task PersistChangesForTrackerInternalAsync<TEntity>(ChangeTracker<TEntity> tracker, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        IEntityPersister<TEntity> entityPersister = Persisters.GetPersisterInstance<TEntity>();

        foreach (ChangeEntry<TEntity> changeEntry in tracker.GetChanges())
        {
            cancellationToken.ThrowIfCancellationRequested();

            // todo: implement persisting changes

            switch (changeEntry.State)
            {
                case EntityState.Added:
                    //await entityPersister.PersistAddedAsync(change.Entity, cancellationToken);
                    break;

                case EntityState.Modified:
                    DoxDocument doxDocument = changeEntry.DoxDocument;
                    if (doxDocument != null)
                        entityPersister.WriteEntity(doxDocument, changeEntry.Entity);
                    break;

                case EntityState.Deleted:
                    //await entityPersister.PersistDeletedAsync(change.Entity, cancellationToken);
                    break;
            }
        }
    }
}
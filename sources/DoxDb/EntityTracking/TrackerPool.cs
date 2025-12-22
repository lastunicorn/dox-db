namespace DustInTheWind.DoxDb.EntityTracking;

/// <summary>
/// Manages a pool of change trackers for different entity types.
/// Provides methods to retrieve or create trackers for specific entity types.
/// </summary>
public class TrackerPool
{
    private readonly Dictionary<Type, object> trackers = [];

    /// <summary>
    /// Gets all tracker entries in the pool.
    /// </summary>
    /// <returns>A collection of key-value pairs containing entity types and their corresponding trackers.</returns>
    public IEnumerable<KeyValuePair<Type, object>> GetAll()
    {
        return trackers;
    }

    /// <summary>
    /// Gets an existing tracker or creates a new one for the specified entity type.
    /// </summary>
    /// <typeparam name="T">The entity type to track.</typeparam>
    /// <returns>A change tracker for the specified entity type.</returns>
    public Tracker<T> GetOrCreateTracker<T>()
        where T : class
    {
        Type entityType = typeof(T);

        if (!trackers.TryGetValue(entityType, out object tracker))
        {
            tracker = new Tracker<T>();
            trackers[entityType] = tracker;
        }

        return (Tracker<T>)tracker;
    }

    /// <summary>
    /// Gets an existing tracker for the specified entity type, or null if not found.
    /// </summary>
    /// <typeparam name="T">The entity type to track.</typeparam>
    /// <returns>A change tracker for the specified entity type, or null if no tracker exists.</returns>
    public Tracker<T> GetTracker<T>()
        where T : class
    {
        Type entityType = typeof(T);

        if (trackers.TryGetValue(entityType, out object tracker))
            return (Tracker<T>)tracker;

        return null;
    }

    public DoxDocument FindDocumentFor<TEntity>(TEntity entity)
        where TEntity : class
    {
        Type entityType = typeof(TEntity);

        bool isTrackerFound = trackers.TryGetValue(entityType, out object tracker);

        if (!isTrackerFound)
            return null;

        Tracker<TEntity> changeTracker = (Tracker<TEntity>)tracker;

        if (tracker == null)
            return null;

        TrackerEntry<TEntity> entry = changeTracker.GetEntry(entity);
        return entry?.DoxDocument;
    }

    public TEntity FindEntityByDocument<TEntity>(DoxDocument doxDocument)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(doxDocument);

        Type entityType = typeof(TEntity);

        if (!trackers.TryGetValue(entityType, out object tracker))
            return null;

        Tracker<TEntity> changeTracker = (Tracker<TEntity>)tracker;
        return changeTracker.FindEntityByDocument(doxDocument);
    }

    public bool MarkAsDeleted<TEntity>(TEntity entity)
        where TEntity : class
    {
        Type entityType = typeof(TEntity);

        bool isTrackerFound = trackers.TryGetValue(entityType, out object tracker);

        if (!isTrackerFound)
            throw new EntityNotTrackedException(entity);

        Tracker<TEntity> changeTracker = (Tracker<TEntity>)tracker;
        TrackerEntry<TEntity> entry = changeTracker.GetEntry(entity);

        if (entry == null)
            throw new EntityNotTrackedException(entity);

        if (entry.State == EntityState.Deleted)
            return false;

        changeTracker.TrackRemove(entity);
        return true;
    }

    public void MarkAsAdded<TEntity>(TEntity entity, DoxDocument doxDocument)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(doxDocument);

        Type entityType = typeof(TEntity);

        Tracker<TEntity> changeTracker = GetOrCreateTracker<TEntity>();
        TrackerEntry<TEntity> entry = changeTracker.GetEntry(entity);

        if (entry != null)
            throw new InvalidOperationException($"Entity of type {entityType.FullName} is already being tracked.");

        changeTracker.TrackAdd(entity, doxDocument);
    }
}
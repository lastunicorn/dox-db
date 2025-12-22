namespace DustInTheWind.DoxDb.EntityTracking;

/// <summary>
/// A change tracker that uses snapshot-based change detection.
/// Similar to Entity Framework's approach, it compares current entity values 
/// with stored snapshots to detect modifications.
/// </summary>
/// <typeparam name="TEntity">The entity type that implements IEntity</typeparam>
public class Tracker<TEntity>
    where TEntity : class
{
    private readonly Dictionary<object, TrackerEntry<TEntity>> entries = [];

    /// <summary>
    /// Gets whether there are any tracked changes.
    /// </summary>
    public bool HasChanges
    {
        get
        {
            DetectChanges();
            return entries.Values.Any(x => x.State != EntityState.Unchanged);
        }
    }

    /// <summary>
    /// Starts tracking an entity as added.
    /// </summary>
    /// <param name="entity">The entity to track as added.</param>
    public void TrackAdd(TEntity entity, DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(doxDocument);

        entries[entity] = new TrackerEntry<TEntity>(entity, doxDocument, EntityState.Added);
    }

    /// <summary>
    /// Starts tracking an entity for changes. Takes an initial snapshot.
    /// </summary>
    /// <param name="entity">The entity to track for changes.</param>
    public void TrackEntity(TEntity entity, DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(doxDocument);

        if (entries.ContainsKey(entity))
            return;

        entries[entity] = new TrackerEntry<TEntity>(entity, doxDocument, EntityState.Unchanged);
    }

    /// <summary>
    /// Marks an entity as deleted.
    /// </summary>
    /// <param name="entity">The entity to mark as deleted.</param>
    public void TrackRemove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entries.TryGetValue(entity, out TrackerEntry<TEntity> existingEntry))
        {
            switch (existingEntry.State)
            {
                case EntityState.Added:
                    entries.Remove(entity);
                    return;

                case EntityState.Modified:
                case EntityState.Unchanged:
                    existingEntry.State = EntityState.Deleted;
                    break;

                case EntityState.Deleted:
                    return;

                default:
                    throw new InvalidOperationException($"Unknown entity state: {existingEntry.State}");
            }
        }
        else
        {
            throw new InvalidOperationException($"Cannot delete untracked entity: {entity.GetType().FullName}");
        }
    }

    /// <summary>
    /// Forces change detection on all tracked entities.
    /// Compares current entity values with their snapshots.
    /// </summary>
    public void DetectChanges()
    {
        foreach (TrackerEntry<TEntity> entry in entries.Values)
            entry.DetectChanges();
    }

    /// <summary>
    /// Gets all tracked changes.
    /// </summary>
    /// <returns>A collection of change entries for entities that have been modified.</returns>
    public IEnumerable<ChangeEntry<TEntity>> GetChanges()
    {
        DetectChanges();

        return entries.Values
            .Where(x => x.State != EntityState.Unchanged)
            .Select(x => new ChangeEntry<TEntity>
            {
                Entity = x.Entity,
                DoxDocument = x.DoxDocument,
                State = x.State
            });
    }

    /// <summary>
    /// Gets the entity entry for a specific entity.
    /// </summary>
    /// <param name="entity">The entity.</param>
    /// <returns>The entity entry, or null if not found.</returns>
    public TrackerEntry<TEntity> GetEntry(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        bool success = entries.TryGetValue(entity, out TrackerEntry<TEntity> entry);

        return success
            ? entry
            : null;
    }

    /// <summary>
    /// Finds an entity associated with the specified document.
    /// </summary>
    /// <param name="doxDocument">The document to search for.</param>
    /// <returns>The entity associated with the document, or null if not found.</returns>
    public TEntity FindEntityByDocument(DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(doxDocument);

        return entries.Values
            .FirstOrDefault(x => x.DoxDocument == doxDocument)
            ?.Entity;
    }

    /// <summary>
    /// Accepts all changes and resets the change tracker.
    /// Takes new snapshots of all unchanged/modified entities and removes deleted entities.
    /// </summary>
    public void AcceptChanges()
    {
        List<object> entriesToRemove = [];

        foreach (KeyValuePair<object, TrackerEntry<TEntity>> kvp in entries)
        {
            TrackerEntry<TEntity> entry = kvp.Value;

            switch (entry.State)
            {
                case EntityState.Deleted:
                    entriesToRemove.Add(kvp.Key);
                    break;

                case EntityState.Added:
                case EntityState.Modified:
                case EntityState.Unchanged:
                    entry.AcceptChanges();
                    break;

                default:
                    throw new InvalidOperationException($"Unknown entity state: {entry.State}");
            }
        }

        foreach (object o in entriesToRemove)
            entries.Remove(o);
    }

    /// <summary>
    /// Clears all tracked entities and their change information.
    /// </summary>
    public void Clear()
    {
        entries.Clear();
    }

    /// <summary>
    /// Gets all tracked entities regardless of their state.
    /// </summary>
    /// <returns>All tracked entities.</returns>
    public IEnumerable<TEntity> GetAllTrackedEntities()
    {
        return entries.Values.Select(x => x.Entity);
    }

    /// <summary>
    /// Stops tracking a specific entity.
    /// </summary>
    /// <param name="entity">The entity to stop tracking.</param>
    /// <returns>True if the entity was being tracked and is now removed, false otherwise.</returns>
    public bool StopTracking(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return entries.Remove(entity);
    }
}
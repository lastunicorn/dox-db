namespace DustInTheWind.DoxDb.EntityTracking;

/// <summary>
/// Represents a change to an entity, including the entity itself and its state.
/// </summary>
/// <typeparam name="T">The type of the entity.</typeparam>
public class ChangeEntry<T>
{
    /// <summary>
    /// Gets or sets the entity that has been changed.
    /// </summary>
    public T Entity { get; set; }

    public DoxDocument DoxDocument { get; set; }

    /// <summary>
    /// Gets or sets the state of the entity (Added, Modified, Deleted, etc.).
    /// </summary>
    public EntityState State { get; set; }
}
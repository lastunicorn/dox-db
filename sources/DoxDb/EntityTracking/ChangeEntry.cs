namespace DustInTheWind.DoxDb.EntityTracking;

/// <summary>
/// Represents a change to an entity, including the entity itself and its state.
/// </summary>
/// <typeparam name="T">The type of the entity.</typeparam>
public class ChangeEntry<T>
{
    public T Entity { get; set; }

    public DoxDocument DoxDocument { get; set; }

    public EntityState State { get; set; }
}
namespace DustInTheWind.DoxDb;

/// <summary>
/// Represents an entity that has a unique identifier.
/// This is a generic interface that can be used by any data persistence framework.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Gets the unique identifier of the entity.
    /// </summary>
    string Id { get; }
}
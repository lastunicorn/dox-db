namespace DustInTheWind.DoxDb.EntityTracking;

public class EntityNotTrackedException : Exception
{
    public object Entity { get; }

    public EntityNotTrackedException(object entity)
        : base(BuildMessage(entity))
    {
        Entity = entity;
    }

    private static string BuildMessage(object entity)
    {
        if (entity == null)
            return "The entity is null and therefore not being tracked.";

        Type entityType = entity.GetType();

        return $"Entity of type '{entityType.FullName}' is not being tracked.";
    }
}

namespace DustInTheWind.DoxDb.EntityPersisting;

public class EntityPersisterCreateException : Exception
{
    public EntityPersisterCreateException(Type entityType)
        : base($"Could not create a persister for entity type '{entityType.FullName}'.")
    {
    }
}
namespace DustInTheWind.DoxDb.EntityPersisting;

public class NotEntityPersisterException : Exception
{
    public NotEntityPersisterException(Type type)
        : base($"The type '{type.FullName}' is not an IEntityPersister<>.")
    {
    }
}

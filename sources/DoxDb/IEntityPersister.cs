namespace DustInTheWind.DoxDb;

public interface IEntityPersister<TEntity>
{
    TEntity ReadEntity(DoxDocument doxDocument);
}
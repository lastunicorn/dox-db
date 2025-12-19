namespace DustInTheWind.DoxDb.EntityPersisting;

public interface IEntityPersister<TEntity>
{
    TEntity ReadEntity(DoxDocument doxDocument);

    void WriteEntity(TEntity entity, DoxDocument doxDocument);
}
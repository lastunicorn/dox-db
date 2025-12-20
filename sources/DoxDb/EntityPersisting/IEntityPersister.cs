
namespace DustInTheWind.DoxDb.EntityPersisting;

public interface IEntityPersister<TEntity>
{
    TEntity Read(DoxDocument doxDocument);

    void Write(TEntity entity, DoxDocument doxDocument);

    bool Delete(DoxDocument doxDocument);
}
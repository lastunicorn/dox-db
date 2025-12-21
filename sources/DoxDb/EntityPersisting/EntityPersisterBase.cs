using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb.EntityPersisting;

public abstract class EntityPersisterBase<TEntity> : IEntityPersister<TEntity>
{
    public TEntity Read(DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(doxDocument);

        using Stream stream = doxDocument.OpenDataStreamForRead();

        return DeserializeEntity(stream, doxDocument);
    }

    protected abstract TEntity DeserializeEntity(Stream stream, DoxDocument doxDocument);

    public void Write(TEntity entity, DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(doxDocument);

        using TransactionalStream transactionalStream = doxDocument.OpenDataStreamForWrite();

        SerializeEntity(entity, transactionalStream, doxDocument);

        transactionalStream.Commit();
    }

    protected abstract void SerializeEntity(TEntity entity, Stream stream, DoxDocument doxDocument);

    public bool Delete(DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(doxDocument);
        return doxDocument.Delete();
    }
}


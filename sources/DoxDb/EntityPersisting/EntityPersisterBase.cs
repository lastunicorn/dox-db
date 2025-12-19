using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb.EntityPersisting;

public abstract class EntityPersisterBase<TEntity> : IEntityPersister<TEntity>
{
    public TEntity ReadEntity(DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(doxDocument);

        using Stream stream = doxDocument.OpenDataStreamForRead();

        return DeserializeEntity(stream, doxDocument);
    }

    protected abstract TEntity DeserializeEntity(Stream stream, DoxDocument doxDocument);

    public void WriteEntity(TEntity entity, DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(doxDocument);

        using BackupStream backupStream = doxDocument.OpenDataStreamForWrite();

        SerializeEntity(entity, backupStream, doxDocument);

        backupStream.Commit();
    }

    protected abstract void SerializeEntity(TEntity entity, Stream stream, DoxDocument doxDocument);

    public bool Delete(DoxDocument doxDocument)
    {
        ArgumentNullException.ThrowIfNull(doxDocument);
        return doxDocument.Delete();
    }
}


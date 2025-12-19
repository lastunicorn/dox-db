using System.Text.Json;
using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb.EntityPersisting;

internal class JsonPersister<TEntity> : IEntityPersister<TEntity>
{
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    public TEntity ReadEntity(DoxDocument doxDocument)
    {
        using Stream stream = doxDocument.OpenDataStream(StreamAccessMode.Read);
        return JsonSerializer.Deserialize<TEntity>(stream);
    }

    public void WriteEntity(DoxDocument doxDocument, TEntity entity)
    {
        using Stream stream = doxDocument.OpenDataStream(StreamAccessMode.Write);
        JsonSerializer.Serialize(stream, entity, jsonSerializerOptions);
    }
}
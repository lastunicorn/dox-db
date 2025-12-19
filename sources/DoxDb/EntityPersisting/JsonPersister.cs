using System.Text.Json;

namespace DustInTheWind.DoxDb.EntityPersisting;

internal class JsonPersister<TEntity> : EntityPersisterBase<TEntity>
{
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    protected override TEntity DeserializeEntity(Stream stream, DoxDocument doxDocument)
    {
        return JsonSerializer.Deserialize<TEntity>(stream);
    }

    protected override void SerializeEntity(TEntity entity, Stream stream, DoxDocument doxDocument)
    {
        JsonSerializer.Serialize(stream, entity, jsonSerializerOptions);
    }
}
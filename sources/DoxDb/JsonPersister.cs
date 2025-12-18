using System.Text.Json;

namespace DustInTheWind.DoxDb;

internal class JsonPersister<TEntity> : IEntityPersister<TEntity>
{
    public TEntity ReadEntity(DoxDocument doxDocument)
    {
        using Stream stream = doxDocument.OpenDataStream();
        return JsonSerializer.Deserialize<TEntity>(stream);
    }
}
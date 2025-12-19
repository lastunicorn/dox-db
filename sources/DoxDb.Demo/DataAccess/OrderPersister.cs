using System.Text.Json;
using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;
using DustInTheWind.DoxDb.EntityPersisting;

namespace DoxDb.Demo.DataAccess;

public class OrderPersister : EntityPersisterBase<Order>
{
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    protected override Order DeserializeEntity(Stream stream, DoxDocument doxDocument)
    {
        JOrder order = JsonSerializer.Deserialize<JOrder>(stream);

        return new Order
        {
            Id = doxDocument.Name,
            Date = order.Date,
            Product = order.Product,
            Price = order.Price
        };
    }

    protected override void SerializeEntity(Order entity, Stream stream, DoxDocument doxDocument)
    {
        JOrder order = new()
        {
            Date = entity.Date,
            Product = entity.Product,
            Price = entity.Price
        };

        JsonSerializer.Serialize(stream, entity, jsonSerializerOptions);
    }
}

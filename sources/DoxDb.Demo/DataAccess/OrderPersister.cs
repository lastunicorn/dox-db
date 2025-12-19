using System.Text.Json;
using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;
using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.EntityPersisting;

namespace DoxDb.Demo.DataAccess;

public class OrderPersister : IEntityPersister<Order>
{
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    public Order ReadEntity(DoxDocument doxDocument)
    {
        using Stream stream = doxDocument.OpenDataStream(StreamAccessMode.Read);

        JOrder order = JsonSerializer.Deserialize<JOrder>(stream);

        return new Order
        {
            Id = doxDocument.Name,
            Date = order.Date,
            Product = order.Product,
            Price = order.Price
        };
    }

    public void WriteEntity(DoxDocument doxDocument, Order entity)
    {
        using Stream stream = doxDocument.OpenDataStream(StreamAccessMode.Write);

        JOrder order = new()
        {
            Date = entity.Date,
            Product = entity.Product,
            Price = entity.Price
        };

        JsonSerializer.Serialize(stream, entity, jsonSerializerOptions);
    }
}

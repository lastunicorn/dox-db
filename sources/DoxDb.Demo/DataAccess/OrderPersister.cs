using System.Text.Json;
using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;

namespace DoxDb.Demo.DataAccess;

public class OrderPersister : IEntityPersister<Order>
{
    public Order ReadEntity(DoxDocument doxDocument)
    {
        using Stream stream = doxDocument.OpenDataStream();

        Order order = JsonSerializer.Deserialize<Order>(stream);
        order.Id = doxDocument.Name;

        return order;
    }
}
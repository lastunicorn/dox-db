using System.Text.Json;
using DustInTheWind.DoxDb;

namespace DoxDb.Demo;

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
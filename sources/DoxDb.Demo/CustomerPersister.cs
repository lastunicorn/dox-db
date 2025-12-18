using System.Text.Json;
using DustInTheWind.DoxDb;

namespace DoxDb.Demo;

public class CustomerPersister : IEntityPersister<Customer>
{
    public Customer ReadEntity(DoxDocument doxDocument)
    {
        using Stream stream = doxDocument.OpenDataStream();

        Customer customer = JsonSerializer.Deserialize<Customer>(stream);
        customer.Id = doxDocument.Name;

        return customer;
    }
}

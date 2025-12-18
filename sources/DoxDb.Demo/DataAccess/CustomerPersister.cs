using System.Text.Json;
using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;

namespace DoxDb.Demo.DataAccess;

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

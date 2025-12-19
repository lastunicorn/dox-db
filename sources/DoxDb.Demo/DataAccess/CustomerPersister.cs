using System.Text.Json;
using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;
using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.EntityPersisting;

namespace DoxDb.Demo.DataAccess;

public class CustomerPersister : IEntityPersister<Customer>
{
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    public Customer ReadEntity(DoxDocument doxDocument)
    {
        using Stream stream = doxDocument.OpenDataStream(StreamAccessMode.Read);

        JCustomer customer = JsonSerializer.Deserialize<JCustomer>(stream);

        return new Customer
        {
            Id = doxDocument.Name,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Age = customer.Age
        };
    }

    public void WriteEntity(DoxDocument doxDocument, Customer entity)
    {
        using Stream stream = doxDocument.OpenDataStream(StreamAccessMode.Write);

        JCustomer customer = new()
        {
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Age = entity.Age
        };

        JsonSerializer.Serialize(stream, customer, jsonSerializerOptions);
    }
}

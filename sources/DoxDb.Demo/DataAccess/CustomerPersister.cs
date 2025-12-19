using System.Text.Json;
using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;
using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.EntityPersisting;

namespace DoxDb.Demo.DataAccess;

public class CustomerPersister : EntityPersisterBase<Customer>
{
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    protected override Customer DeserializeEntity(Stream stream, DoxDocument doxDocument)
    {
        JCustomer customer = JsonSerializer.Deserialize<JCustomer>(stream);

        return new Customer
        {
            Id = doxDocument.Name,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Age = customer.Age
        };
    }

    protected override void SerializeEntity(Customer entity, Stream stream, DoxDocument doxDocument)
    {
        JCustomer customer = new()
        {
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Age = entity.Age
        };

        JsonSerializer.Serialize(stream, customer, jsonSerializerOptions);
    }
}

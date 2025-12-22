using DustInTheWind.DoxDb.EntityPersisting;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxDatabaseTests;

public sealed class GetTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public GetTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void CallingGetTwice_ShouldReturnSameInstancesForSameEntities()
    {
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.testcustomer.json", "john", "{\"FirstName\":\"John\",\"LastName\":\"Doe\",\"Age\":30}");
        
        temporaryDatabase.CreateSubdirectory("jane");
        temporaryDatabase.CreateTextFile("jane.testcustomer.json", "jane", "{\"FirstName\":\"Jane\",\"LastName\":\"Smith\",\"Age\":25}");

        TestDatabase database = new(temporaryDatabase.RootPath);

        List<TestCustomer> firstCall = database.Get<TestCustomer>().ToList();
        List<TestCustomer> secondCall = database.Get<TestCustomer>().ToList();

        firstCall.Should().HaveCount(2);
        secondCall.Should().HaveCount(2);

        TestCustomer firstCallJohn = firstCall.Single(x => x.Id == "john");
        TestCustomer secondCallJohn = secondCall.Single(x => x.Id == "john");
        firstCallJohn.Should().BeSameAs(secondCallJohn, "because Get should return the same instance for the same entity");

        TestCustomer firstCallJane = firstCall.Single(x => x.Id == "jane");
        TestCustomer secondCallJane = secondCall.Single(x => x.Id == "jane");
        firstCallJane.Should().BeSameAs(secondCallJane, "because Get should return the same instance for the same entity");
    }

    private class TestDatabase : DoxDatabase
    {
        public TestDatabase(string rootPath)
            : base(rootPath)
        {
            Persisters.Add<TestCustomerPersister>();
        }
    }

    private class TestCustomer
    {
        public string Id { get; set; }
        
        public string FirstName { get; set; }
        
        public string LastName { get; set; }
        
        public int Age { get; set; }
    }

    private class TestCustomerPersister : EntityPersisterBase<TestCustomer>
    {
        protected override TestCustomer DeserializeEntity(Stream stream, DoxDocument doxDocument)
        {
            using StreamReader reader = new(stream);
            string json = reader.ReadToEnd();
            
            System.Text.Json.JsonDocument doc = System.Text.Json.JsonDocument.Parse(json);
            System.Text.Json.JsonElement root = doc.RootElement;

            return new TestCustomer
            {
                Id = doxDocument.Name,
                FirstName = root.GetProperty("FirstName").GetString(),
                LastName = root.GetProperty("LastName").GetString(),
                Age = root.GetProperty("Age").GetInt32()
            };
        }

        protected override void SerializeEntity(TestCustomer entity, Stream stream, DoxDocument doxDocument)
        {
            using StreamWriter writer = new (stream);
            writer.Write($"{{\"FirstName\":\"{entity.FirstName}\",\"LastName\":\"{entity.LastName}\",\"Age\":{entity.Age}}}");
        }
    }
}

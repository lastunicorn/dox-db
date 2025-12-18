using DustInTheWind.DoxDb;

namespace DoxDb.Demo;

internal class DemoDatabase : DoxDatabase
{
    public DemoDatabase(string rootPath)
        : base(rootPath)
    {
        AddPersister<CustomerPersister>();
        AddPersister<OrderPersister>();
    }
}

using DustInTheWind.DoxDb;

namespace DoxDb.Demo.DataAccess;

internal class DemoDatabase : DoxDatabase
{
    public DemoDatabase(string rootPath)
        : base(rootPath)
    {
        AddPersister<CustomerPersister>();
        AddPersister<OrderPersister>();
    }
}

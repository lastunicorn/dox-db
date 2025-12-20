using DoxDb.Demo.Domain;
using DustInTheWind.DoxDb;

namespace DoxDb.Demo.DataAccess;

internal class DemoDatabase : DoxDatabase
{
    public DemoDatabase(string rootPath)
        : base(rootPath)
    {
        Persisters.Add<CustomerPersister>();
        Persisters.Add<OrderPersister>();
    }
}

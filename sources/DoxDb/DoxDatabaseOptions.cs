using DustInTheWind.DoxDb.EntityPersisting;

namespace DustInTheWind.DoxDb;

public class DoxDatabaseOptions
{
    public string RootPath { get; set; }

    public IPersisterFactory PersisterFactory { get; set; }
}

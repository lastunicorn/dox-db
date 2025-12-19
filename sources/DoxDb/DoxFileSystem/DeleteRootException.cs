namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DeleteRootException : Exception
{
    public DoxDirectory DoxDirectory { get; }

    public DeleteRootException(DoxDirectory doxDirectory)
        : base("Deleting the database's root directory is not allowed.")
    {
        DoxDirectory = doxDirectory;
    }
}
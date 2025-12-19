namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DocumentHasDependenciesException : Exception
{
    public DoxDirectory DoxDirectory { get; }

    public DocumentHasDependenciesException(DoxDirectory doxDirectory)
        : base("The document directory contains additional files or directories.")
    {
        DoxDirectory = doxDirectory;
    }
}

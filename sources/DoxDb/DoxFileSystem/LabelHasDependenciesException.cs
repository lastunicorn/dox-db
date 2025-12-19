namespace DustInTheWind.DoxDb.DoxFileSystem;

public class LabelHasDependenciesException : Exception
{
    public DoxDirectory DoxDirectory { get; }

    public LabelHasDependenciesException(DoxDirectory doxDirectory)
        : base("The label directory contains additional files or directories.")
    {
        DoxDirectory = doxDirectory;
    }
}

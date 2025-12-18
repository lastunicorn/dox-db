using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb;

public class DoxDocument
{
    private readonly DoxFile doxFile;
    private readonly DoxDirectory doxDirectory;

    public string Type { get; }

    public string Name { get; }

    public DoxDocument Parent { get; set; }

    public List<DoxDocument> Children { get; } = [];

    public DoxDocument(DoxFile doxFile)
    {
        this.doxFile = doxFile ?? throw new ArgumentNullException(nameof(doxFile));

        Type = doxFile.DocumentType;
        Name = doxFile.DocumentName;
    }

    public DoxDocument(DoxDirectory doxDirectory)
    {
        this.doxDirectory = doxDirectory ?? throw new ArgumentNullException(nameof(doxDirectory));

        Type = doxDirectory.DocumentType;
        Name = doxDirectory.DocumentName;
    }

    public DoxDocument()
    {
    }

    public Stream OpenDataStream()
    {
        if (doxFile != null)
            return doxFile.OpenDataStream();

        if (doxDirectory != null)
            return doxDirectory.OpenDataStream();

        throw new InvalidOperationException("Document has no associated file or directory.");
    }
}
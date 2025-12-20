using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb;

internal class StorageCrawler
{
    private readonly string rootPath;

    public List<DoxDocument> Documents { get; } = [];

    public StorageCrawler(string rootPath)
    {
        this.rootPath = rootPath ?? throw new ArgumentNullException(nameof(rootPath));
    }

    public void Run()
    {
        Documents.Clear();

        DoxRootDirectory doxRootDirectory = new(rootPath);
        ProcessChildDocuments(doxRootDirectory);
    }

    private void ProcessChildDocuments(DoxDirectory doxDirectory, DoxDocument parentDocument = null)
    {
        foreach (DoxFile doxFile in doxDirectory.ChildDocumentFiles)
        {
            DoxDocument childDocument = new(doxFile)
            {
                Parent = parentDocument
            };

            if (parentDocument != null)
                parentDocument.Children.Add(childDocument);
            else
                Documents.Add(childDocument);
        }

        foreach (DoxDirectory childDoxDirectory in doxDirectory.ChildDocumentDirectories)
        {
            DoxDocument childDocument = new(childDoxDirectory)
            {
                Parent = parentDocument
            };

            if (parentDocument != null)
                parentDocument.Children.Add(childDocument);
            else
                Documents.Add(childDocument);

            ProcessChildDocuments(childDoxDirectory, childDocument);
        }

        foreach (DoxDirectory childLabelDirectory in doxDirectory.LabelDirectories)
        {
            ProcessChildDocuments(childLabelDirectory, parentDocument);
        }
    }
}

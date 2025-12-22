using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb;

public class DoxRootDocument : DoxDocument
{
    private readonly DoxDatabase parentDatabase;

    public override DoxDatabase Database => parentDatabase;

    public bool IsLoaded { get; private set; }

    public DoxRootDocument(DoxDatabase parentDatabase)
        : base()
    {
        this.parentDatabase = parentDatabase ?? throw new ArgumentNullException(nameof(parentDatabase));
    }

    public void Load()
    {
        Children.Clear();

        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(parentDatabase.RootPath);
        ProcessChildDocuments(doxRootDirectory, this);

        IsLoaded = true;
    }

    private static void ProcessChildDocuments(DoxDirectory currentDirectory, DoxDocument parentDocument)
    {
        ProcessChildDocumentFiles(currentDirectory, parentDocument);
        ProcessChildDocumentDirectories(currentDirectory, parentDocument);
        ProcessChildLabelDirectories(currentDirectory, parentDocument);
    }

    private static void ProcessChildDocumentFiles(DoxDirectory currentDirectory, DoxDocument parentDocument)
    {
        foreach (DoxFile doxFile in currentDirectory.ChildDocumentFiles)
        {
            DoxDocument childDocument = new(doxFile)
            {
                Parent = parentDocument
            };

            parentDocument.Children.Add(childDocument);
        }
    }

    private static void ProcessChildDocumentDirectories(DoxDirectory currentDirectory, DoxDocument parentDocument)
    {
        foreach (DoxDirectory childDoxDirectory in currentDirectory.ChildDocumentDirectories)
        {
            DoxDocument childDocument = new(childDoxDirectory)
            {
                Parent = parentDocument
            };

            parentDocument.Children.Add(childDocument);

            ProcessChildDocuments(childDoxDirectory, childDocument);
        }
    }

    private static void ProcessChildLabelDirectories(DoxDirectory currentDirectory, DoxDocument parentDocument)
    {
        foreach (DoxDirectory childLabelDirectory in currentDirectory.LabelDirectories)
            ProcessChildDocuments(childLabelDirectory, parentDocument);
    }
}
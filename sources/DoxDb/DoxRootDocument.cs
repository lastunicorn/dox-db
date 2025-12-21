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

    internal void Load()
    {
        Children.Clear();

        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(parentDatabase.RootPath);
        ProcessChildDocuments(doxRootDirectory);

        IsLoaded = true;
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
                Children.Add(childDocument);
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
                Children.Add(childDocument);

            ProcessChildDocuments(childDoxDirectory, childDocument);
        }

        foreach (DoxDirectory childLabelDirectory in doxDirectory.LabelDirectories)
        {
            ProcessChildDocuments(childLabelDirectory, parentDocument);
        }
    }
}
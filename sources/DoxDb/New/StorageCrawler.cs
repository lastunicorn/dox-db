namespace DustInTheWind.DoxDb.New;

public class StorageCrawler
{
    private readonly string rootPath;

    public List<DocumentMetadata> Documents { get; } = [];

    public StorageCrawler(string rootPath)
    {
        this.rootPath = rootPath ?? throw new ArgumentNullException(nameof(rootPath));
    }

    public void Open()
    {
        DoxRootDirectory rootDirectory = new(rootPath);

        IEnumerable<DocumentMetadata> doxDocumentMetadatas = EnumerateChildDocuments(rootDirectory);
        Documents.AddRange(doxDocumentMetadatas);
    }

    /// <summary>
    /// Identifies and yields all child document metadata found in the given directory.
    /// </summary>
    private IEnumerable<DocumentMetadata> EnumerateChildDocuments(DoxDirectory doxDirectory)
    {
        foreach (DoxFile doxFile in doxDirectory.DocumentFiles)
        {
            DocumentMetadata documentMetadata = new()
            {
                TypeId = doxFile.DocumentType,
                Parent = null
            };

            yield return documentMetadata;
        }

        foreach (DoxDirectory childDoxDirectory in doxDirectory.DocumentDirectories)
        {
            DocumentMetadata doxDocumentMetadata = new()
            {
                TypeId = childDoxDirectory.DocumentType,
                Parent = null
            };

            IEnumerable<DocumentMetadata> childDoxDocumentMetadatas = EnumerateChildDocuments(childDoxDirectory);

            foreach (DocumentMetadata childDoxDocumentMetadata in childDoxDocumentMetadatas)
                doxDocumentMetadata.Children.Add(childDoxDocumentMetadata);

            yield return doxDocumentMetadata;
        }
    }
}

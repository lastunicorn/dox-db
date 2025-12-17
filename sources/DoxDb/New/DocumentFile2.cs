namespace DustInTheWind.DoxDb.New;

internal class DocumentFile2
{
    private const string DoxDocumentPrefix = "dox-";
    private const string Extension = ".json";

    public string TypeId { get; }

    public bool IsValid { get; }

    public DocumentFile2(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        string fileName = Path.GetFileNameWithoutExtension(filePath);

        bool isJsonFile = Path.GetExtension(filePath).Equals(Extension, StringComparison.OrdinalIgnoreCase);
        if (!isJsonFile)
            return;

        bool isDoxDocument = fileName.StartsWith(DoxDocumentPrefix) && fileName.Length > DoxDocumentPrefix.Length;
        if (isDoxDocument)
        {
            TypeId = fileName.Substring(DoxDocumentPrefix.Length);
            IsValid = true;
        }
    }
}

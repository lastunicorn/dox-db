namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxFileAnalysis
{
    private const string DocumentPrefix = "dox-";
    private const string DocumentExtension = ".json";

    private string fileName;

    public string FilePath { get; }

    public DoxFileType DoxFileType { get; private set; }

    public string DocumentType { get; private set; }

    public string DocumentName { get; private set; }

    public DoxFileAnalysis(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        FilePath = path;

        Analyze();
    }

    private void Analyze()
    {
        fileName = Path.GetFileName(FilePath);

        // Check if it's a dox document file (pattern: dox-<name>.<type>.json)
        bool isDoxDocument = fileName.StartsWith(DocumentPrefix, StringComparison.OrdinalIgnoreCase) &&
            fileName.EndsWith(DocumentExtension, StringComparison.OrdinalIgnoreCase) &&
            fileName.Length > DocumentPrefix.Length + DocumentExtension.Length;

        if (isDoxDocument)
        {
            DoxFileType = DoxFileType.DoxDocument;
            ParseDoxDocumentNameAndType(fileName);
            return;
        }

        // Check if it's a data file (pattern: <directoryName>.<type>.json)
        if (TryParseDataFile())
        {
            DoxFileType = DoxFileType.DataFile;
            return;
        }

        DoxFileType = DoxFileType.Other;
    }

    private void ParseDoxDocumentNameAndType(string fileName)
    {
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);

        // Remove the "dox-" prefix
        string nameAndType = fileNameWithoutExtension.Substring(DocumentPrefix.Length);

        // Find the last dot to separate name and type
        int lastDotIndex = nameAndType.LastIndexOf('.');

        if (lastDotIndex > 0 && lastDotIndex < nameAndType.Length - 1)
        {
            DocumentName = nameAndType.Substring(0, lastDotIndex);
            DocumentType = nameAndType.Substring(lastDotIndex + 1);
        }
        else
        {
            DocumentName = nameAndType;
            DocumentType = string.Empty;
        }
    }

    private bool TryParseDataFile()
    {
        string fileName = Path.GetFileNameWithoutExtension(FilePath);
        string directoryName = Path.GetDirectoryName(FilePath);

        if (directoryName == null)
            return false;

        directoryName = Path.GetFileName(directoryName);

        // Check if the file name follows the pattern <directoryName>.<type>.json
        if (fileName.StartsWith(directoryName + ".", StringComparison.OrdinalIgnoreCase))
        {
            string extension = Path.GetExtension(FilePath);
            if (extension.Equals(".json", StringComparison.OrdinalIgnoreCase))
            {
                // Extract the document type from the file name
                int startIndex = directoryName.Length + 1; // +1 for the dot
                if (startIndex < fileName.Length)
                {
                    DocumentType = fileName.Substring(startIndex);
                    DocumentName = directoryName;
                    return true;
                }
            }
        }

        return false;
    }
}

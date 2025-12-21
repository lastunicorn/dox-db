using System.Text;

namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxFile
{
    private const string DocumentPrefix = "dox-";
    private const string DocumentExtension = ".json";

    public string FilePath { get; }

    public bool IsDoxData { get; private set; }

    public bool IsDoxDocument { get; }

    public string DocumentType { get; private set; }

    public string DocumentName { get; private set; }

    public DoxDirectory Parent { get; set; }

    public DoxFile(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        FilePath = path;

        string fileName = Path.GetFileName(path);

        // Check if it's a dox document file (pattern: dox-<name>.<type>.json)
        IsDoxDocument = fileName.StartsWith(DocumentPrefix, StringComparison.OrdinalIgnoreCase) &&
            fileName.EndsWith(DocumentExtension, StringComparison.OrdinalIgnoreCase) &&
            fileName.Length > DocumentPrefix.Length + DocumentExtension.Length;

        if (IsDoxDocument)
            ParseDocumentNameAndType(fileName);

        UpdateIsDoxData();
    }

    private void ParseDocumentNameAndType(string fileName)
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

    private void UpdateIsDoxData()
    {
        string fileName = Path.GetFileNameWithoutExtension(FilePath);
        string directoryName = Path.GetDirectoryName(FilePath);

        if (directoryName == null)
        {
            IsDoxData = false;
            return;
        }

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
                    IsDoxData = true;
                    return;
                }
            }
        }

        IsDoxData = false;
    }

    public Stream OpenDataStreamForRead()
    {
        return File.OpenRead(FilePath);
    }

    public TransactionalStream OpenDataStreamForWrite()
    {
        return new TransactionalStream(FilePath);
    }

    public bool Delete()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
            return true;
        }

        return false;
    }

    public override string ToString()
    {
        StringBuilder sb = new();

        if (IsDoxData)
        {
            sb.Append("Dox Data File: " + FilePath);
        }
        else if (IsDoxDocument)
        {
            sb.Append("Dox Document File: ");
            sb.Append($"Type='{DocumentType}', ");
            sb.Append($"Name='{DocumentName}'");
        }
        else
        {
            sb.Append("Non-Dox File");
        }

        return sb.ToString();
    }
}

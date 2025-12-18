using System.Text;

namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxFile
{
    private const string DocumentPrefix = "dox-";
    private const string DocumentExtension = ".json";
    private readonly string path;

    public bool IsDoxData { get; }

    public bool IsDoxDocument { get; }

    public string DocumentType { get; set; }

    public string DocumentName { get; set; }

    public DoxDirectory Parent { get; set; }

    public DoxFile(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        this.path = path;

        string fileName = Path.GetFileName(path);

        IsDoxData = fileName.Equals("dox-data.json", StringComparison.OrdinalIgnoreCase);

        if (!IsDoxData)
        {
            IsDoxDocument = fileName.Length > DocumentPrefix.Length + DocumentExtension.Length &&
                fileName.StartsWith(DocumentPrefix, StringComparison.OrdinalIgnoreCase) &&
                fileName.EndsWith(DocumentExtension, StringComparison.OrdinalIgnoreCase);

            if (IsDoxDocument)
            {
                DocumentType = GetDocumentType(fileName);
                DocumentName = GetDocumentName(fileName);
            }
        }
    }

    private static string GetDocumentType(string fileName)
    {
        int startIndex = DocumentPrefix.Length;
        int endIndex = fileName.IndexOf('-', startIndex);

        if (endIndex == -1)
            return string.Empty;

        return fileName.Substring(startIndex, endIndex - startIndex);
    }

    private string GetDocumentName(string fileName)
    {
        int startIndex = DocumentPrefix.Length + DocumentType.Length + 1;
        int endIndex = fileName.Length - DocumentExtension.Length;

        if (startIndex >= endIndex)
            return string.Empty;

        return fileName.Substring(startIndex, endIndex - startIndex);
    }

    internal Stream OpenDataStream(StreamAccessMode streamAccessMode)
    {
        // todo: must implement a file backup strategy when opening a write stream

        return streamAccessMode switch
        {
            StreamAccessMode.Read => File.OpenRead(path),
            StreamAccessMode.Write => File.Open(path, FileMode.Create, FileAccess.Write),
            _ => throw new ArgumentOutOfRangeException(nameof(streamAccessMode), streamAccessMode, null)
        };
    }

    public override string ToString()
    {
        StringBuilder sb = new();

        if (IsDoxData)
        {
            sb.Append("Dox Data File");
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

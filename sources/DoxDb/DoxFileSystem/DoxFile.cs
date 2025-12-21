using System.Text;

namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxFile
{
    public string FilePath { get; }

    public bool IsDataFile { get; }

    public bool IsDoxDocument { get; }

    public string DocumentType { get; }

    public string DocumentName { get; }

    public DoxDirectory Parent { get; set; }

    public DoxFile(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        FilePath = path;
        DoxFileAnalysis fileAnalysis = new(path);

        IsDataFile = fileAnalysis.DoxFileType == DoxFileType.DataFile;
        IsDoxDocument = fileAnalysis.DoxFileType == DoxFileType.DoxDocument;
        DocumentType = fileAnalysis.DocumentType;
        DocumentName = fileAnalysis.DocumentName;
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

        if (IsDataFile)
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

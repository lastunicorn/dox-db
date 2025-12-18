using System.Text;

namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxDirectory
{
    private readonly string path;

    private readonly List<DoxFile> documentFiles = [];
    private readonly List<DoxFile> attachmentFiles = [];
    private readonly List<DoxFile> orphanFiles = [];
    private readonly List<DoxDirectory> documentDirectories = [];
    private readonly List<DoxDirectory> labelDirectories = [];

    public IReadOnlyList<DoxFile> DocumentFiles => documentFiles;

    public IReadOnlyList<DoxFile> AttachmentFiles => attachmentFiles;

    public IReadOnlyList<DoxFile> OrphanFiles => orphanFiles;

    public IReadOnlyList<DoxDirectory> DocumentDirectories => documentDirectories;

    public IReadOnlyList<DoxDirectory> LabelDirectories => labelDirectories;

    public DoxDirectoryType DirectoryType { get; private set; }

    public string DocumentType { get; private set; }

    public string DocumentName { get; private set; }

    public DoxDirectory Parent { get; set; }

    public DoxDirectory(string path, bool isRoot = false)
    {
        this.path = path ?? throw new ArgumentNullException(nameof(path));

        if (isRoot)
            AnalyzeAsRoot();
        else
            AnalyzeAsNormal();
    }

    private void AnalyzeAsRoot()
    {
        DirectoryType = DoxDirectoryType.Root;

        if (!Directory.Exists(path))
            return;

        IEnumerable<DoxFile> doxFiles = Directory.GetFiles(path)
               .Select(x => new DoxFile(x));

        foreach (DoxFile doxFile in doxFiles)
        {
            if (doxFile.IsDoxDocument)
                documentFiles.Add(doxFile);
            else
                orphanFiles.Add(doxFile);
        }

        IEnumerable<DoxDirectory> doxDirectories = Directory.GetDirectories(path)
           .Select(x => new DoxDirectory(x));

        foreach (DoxDirectory doxDirectory in doxDirectories)
        {
            if (doxDirectory.DirectoryType == DoxDirectoryType.Document)
                documentDirectories.Add(doxDirectory);
            else
                labelDirectories.Add(doxDirectory);
        }
    }

    private void AnalyzeAsNormal()
    {
        if (!Directory.Exists(path))
            return;

        DirectoryType = DoxDirectoryType.Label;

        IEnumerable<DoxFile> doxFiles = Directory.GetFiles(path)
               .Select(x => new DoxFile(x));

        foreach (DoxFile doxFile in doxFiles)
        {
            if (doxFile.IsDoxData)
            {
                DirectoryType = DoxDirectoryType.Document;
            }
            else if (doxFile.IsDoxDocument)
            {
                doxFile.Parent = this;
                documentFiles.Add(doxFile);
            }
            else if (DirectoryType == DoxDirectoryType.Document)
            {
                doxFile.Parent = this;
                attachmentFiles.Add(doxFile);
            }
            else
            {
                doxFile.Parent = this;
                orphanFiles.Add(doxFile);
            }
        }

        IEnumerable<DoxDirectory> doxDirectories = Directory.GetDirectories(path)
           .Select(x => new DoxDirectory(x));

        foreach (DoxDirectory doxDirectory in doxDirectories)
        {
            doxDirectory.Parent = this;

            if (doxDirectory.DirectoryType == DoxDirectoryType.Document)
                documentDirectories.Add(doxDirectory);
            else
                labelDirectories.Add(doxDirectory);
        }

        if (DirectoryType == DoxDirectoryType.Document)
        {
            string directoryName = Path.GetFileName(path);

            int pos = directoryName.IndexOf('-');

            if (pos >= 0)
            {
                DocumentType = directoryName[..pos];
                DocumentName = directoryName[(pos + 1)..];
            }
        }
    }

    public Stream OpenDataStream(StreamAccessMode streamAccessMode)
    {
        string filePath = Path.Combine(path, "dox-data.json");

        // todo: must implement a file backup strategy when opening a write stream

        return streamAccessMode switch
        {
            StreamAccessMode.Read => File.OpenRead(filePath),
            StreamAccessMode.Write => File.Open(filePath, FileMode.Create, FileAccess.Write),
            _ => throw new ArgumentOutOfRangeException(nameof(streamAccessMode), streamAccessMode, null)
        };
    }

    public override string ToString()
    {
        StringBuilder sb = new();

        sb.Append(DirectoryType switch
        {
            DoxDirectoryType.Root => "Dox Root Directory",
            DoxDirectoryType.Document => $"Dox Document Directory: {DocumentType}-{DocumentName}",
            DoxDirectoryType.Label => "Dox Label Directory",
            _ => "Unknown Dox Directory Type"
        });

        return sb.ToString();
    }
}

using System.Text;

namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxDirectory
{
    private readonly string path;

    private readonly List<DoxFile> childDocumentFiles = [];
    private readonly List<DoxFile> attachmentFiles = [];
    private readonly List<DoxFile> orphanFiles = [];
    private readonly List<DoxDirectory> childDocumentDirectories = [];
    private readonly List<DoxDirectory> labelDirectories = [];

    public string DirectoryPath => path;

    public IReadOnlyList<DoxFile> ChildDocumentFiles => childDocumentFiles;

    public IReadOnlyList<DoxFile> AttachmentFiles => attachmentFiles;

    public IReadOnlyList<DoxFile> OrphanFiles => orphanFiles;

    public IReadOnlyList<DoxDirectory> ChildDocumentDirectories => childDocumentDirectories;

    public IReadOnlyList<DoxDirectory> LabelDirectories => labelDirectories;

    public DoxDirectoryType DirectoryType { get; private set; }

    public string DocumentType { get; private set; }

    public string DocumentName { get; private set; }

    public string LabelName { get; private set; }

    public DoxDirectory Parent { get; set; }

    public bool HasDependencies =>
        childDocumentFiles.Count != 0 ||
        attachmentFiles.Count != 0 ||
        orphanFiles.Count != 0 ||
        childDocumentDirectories.Count != 0 |
        labelDirectories.Count != 0;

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

        DoxDirectoryAnalysis directoryAnalysis = new(path);

        foreach (DoxFile doxFile in directoryAnalysis.ChildDocumentFiles)
            childDocumentFiles.Add(doxFile);

        foreach (DoxFile doxFile in directoryAnalysis.DependentFiles)
            orphanFiles.Add(doxFile);

        if (directoryAnalysis.DataFile != null)
            orphanFiles.Add(directoryAnalysis.DataFile);

        foreach (DoxDirectory doxDirectory in directoryAnalysis.ChildDocumentDirectories)
            childDocumentDirectories.Add(doxDirectory);

        foreach (DoxDirectory doxDirectory in directoryAnalysis.LabelDirectories)
            labelDirectories.Add(doxDirectory);
    }

    private void AnalyzeAsNormal()
    {
        if (!Directory.Exists(path))
            return;

        DirectoryType = DoxDirectoryType.Unknown;

        DoxDirectoryAnalysis directoryAnalysis = new(path);

        if (directoryAnalysis.DataFile != null)
        {
            DirectoryType = DoxDirectoryType.Document;

            foreach (DoxFile doxFile in directoryAnalysis.DependentFiles)
            {
                doxFile.Parent = this;
                attachmentFiles.Add(doxFile);
            }

            string directoryName = Path.GetFileName(path);

            int pos = directoryName.IndexOf('-');

            if (pos >= 0)
            {
                DocumentType = directoryName[..pos];
                DocumentName = directoryName[(pos + 1)..];
            }
        }
        else
        {
            DirectoryType = DoxDirectoryType.Label;

            foreach (DoxFile doxFile in directoryAnalysis.DependentFiles)
            {
                doxFile.Parent = this;
                orphanFiles.Add(doxFile);
            }

            LabelName = Path.GetFileName(path);
        }

        foreach (DoxFile doxFile in directoryAnalysis.ChildDocumentFiles)
        {
            doxFile.Parent = this;
            childDocumentFiles.Add(doxFile);
        }

        foreach (DoxDirectory doxDirectory in directoryAnalysis.ChildDocumentDirectories)
        {
            doxDirectory.Parent = this;
            childDocumentDirectories.Add(doxDirectory);
        }

        foreach (DoxDirectory doxDirectory in directoryAnalysis.LabelDirectories)
        {
            doxDirectory.Parent = this;
            labelDirectories.Add(doxDirectory);
        }
    }

    public Stream OpenDataStreamForRead()
    {
        string filePath = Path.Combine(path, "dox-data.json");
        return File.OpenRead(filePath);
    }

    public BackupStream OpenDataStreamForWrite()
    {
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        string filePath = Path.Combine(path, "dox-data.json");
        return new BackupStream(filePath);
    }

    public bool Delete(bool force = false)
    {
        switch (DirectoryType)
        {
            case DoxDirectoryType.Root:
                throw new DeleteRootException(this);

            case DoxDirectoryType.Label:
                return DeleteLabelDirectory(force);

            case DoxDirectoryType.Document:
                return DeleteDocumentDirectory(force);

            case DoxDirectoryType.Unknown:
                throw new InvalidOperationException("Unknown directory type.");

            default:
                throw new InvalidOperationException("Invalid directory type.");
        }
    }

    private bool DeleteLabelDirectory(bool force)
    {
        if (!Directory.Exists(path))
            return false;

        if (HasDependencies && !force)
            throw new LabelHasDependenciesException(this);

        Directory.Delete(path, recursive: true);
        return true;
    }

    private bool DeleteDocumentDirectory(bool force)
    {
        if (!Directory.Exists(path))
            return false;

        if (HasDependencies && !force)
            throw new DocumentHasDependenciesException(this);

        Directory.Delete(path, recursive: true);
        return true;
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

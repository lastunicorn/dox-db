using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb;

public class DoxDocument
{
    private readonly DoxFile underlyingFile;
    private DoxDirectory underlyingDirectory;

    private DoxDocument parent;

    public string Type { get; }

    public string Name { get; }

    public string FullPath
    {
        get
        {
            if (underlyingFile != null)
                return Path.GetDirectoryName(underlyingFile.FilePath);

            if (underlyingDirectory != null)
                return underlyingDirectory.DirectoryPath;

            return null;
        }
    }

    public DoxDocument Parent
    {
        get => parent;
        set
        {
            DoxDocument oldParent = parent;
            parent = value;

            ParentChangedEventArgs args = new(oldParent, parent);
            OnParentChanged(args);
        }
    }

    public DoxDocumentCollection Children { get; }

    public event EventHandler<ParentChangedEventArgs> ParentChanged;

    public DoxDocument(DoxFile underlyingFile)
    {
        this.underlyingFile = underlyingFile ?? throw new ArgumentNullException(nameof(underlyingFile));

        Type = underlyingFile.DocumentType;
        Name = underlyingFile.DocumentName;

        Children = new DoxDocumentCollection(this);
    }

    public DoxDocument(DoxDirectory underlyingDirectory)
    {
        this.underlyingDirectory = underlyingDirectory ?? throw new ArgumentNullException(nameof(underlyingDirectory));

        Type = underlyingDirectory.DocumentType;
        Name = underlyingDirectory.DocumentName;

        Children = new DoxDocumentCollection(this);
    }

    public DoxDocument(string type, string name, string parentPath)
    {
        ArgumentNullException.ThrowIfNull(parentPath);

        Type = type ?? throw new ArgumentNullException(nameof(type));
        Name = name ?? throw new ArgumentNullException(nameof(name));

        Children = new DoxDocumentCollection(this);

        string fullPath = Path.Combine(parentPath, $"{type}-{name}");
        underlyingDirectory = new DoxDirectory(fullPath);
    }

    public Stream OpenDataStreamForRead()
    {
        if (underlyingFile != null)
            return underlyingFile.OpenDataStreamForRead();

        if (underlyingDirectory != null)
            return underlyingDirectory.OpenDataStreamForRead();

        throw new InvalidOperationException("Document has no associated file or directory.");
    }

    public BackupStream OpenDataStreamForWrite()
    {
        if (underlyingFile != null)
            return underlyingFile.OpenDataStreamForWrite();

        if (underlyingDirectory != null)
            return underlyingDirectory.OpenDataStreamForWrite();

        throw new InvalidOperationException("Document has no associated file or directory.");
    }

    public bool Delete()
    {
        if (underlyingFile != null)
            return underlyingFile.Delete();

        if (underlyingDirectory != null)
            return underlyingDirectory.Delete(true);

        return false;
    }

    private void OnParentChanged(ParentChangedEventArgs args)
    {
        ParentChanged?.Invoke(this, args);
    }
}
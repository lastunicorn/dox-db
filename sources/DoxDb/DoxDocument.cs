using DustInTheWind.DoxDb.DoxFileSystem;

namespace DustInTheWind.DoxDb;

public class DoxDocument
{
    private readonly DoxFile underlyingFile;
    private DoxDirectory underlyingDirectory;

    private DoxDocument parent;

    public string Type { get; }

    public string Name { get; }

    public virtual DoxDatabase Database => Parent?.Database;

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

    public DoxAttachmentCollection Attachments { get; }

    public event EventHandler<ParentChangedEventArgs> ParentChanged;

    public DoxDocument(DoxFile underlyingFile)
        : this()
    {
        this.underlyingFile = underlyingFile ?? throw new ArgumentNullException(nameof(underlyingFile));

        Type = underlyingFile.DocumentType;
        Name = underlyingFile.DocumentName;
    }

    public DoxDocument(DoxDirectory underlyingDirectory)
        : this()
    {
        this.underlyingDirectory = underlyingDirectory ?? throw new ArgumentNullException(nameof(underlyingDirectory));

        Type = underlyingDirectory.DocumentType;
        Name = underlyingDirectory.DocumentName;
    }

    public DoxDocument(string type, string name)
        : this()
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    internal DoxDocument()
    {
        Children = new DoxDocumentCollection(this);
        Attachments = new DoxAttachmentCollection(this);
    }

    public Stream OpenDataStreamForRead()
    {
        if (underlyingFile != null)
            return underlyingFile.OpenDataStreamForRead();

        if (underlyingDirectory != null)
            return underlyingDirectory.OpenDataStreamForRead();

        throw new InvalidOperationException("Document has no associated file or directory.");
    }

    public TransactionalStream OpenDataStreamForWrite()
    {
        if (underlyingFile != null)
            return underlyingFile.OpenDataStreamForWrite();

        if (underlyingDirectory != null)
            return underlyingDirectory.OpenDataStreamForWrite();

        string parentPath = Parent?.FullPath ?? Database?.RootPath;

        if (parentPath == null)
            throw new InvalidOperationException("Cannot create document data stream because parent path is not available.");

        underlyingDirectory = DoxDirectory.CreateNewDocument(parentPath, Name, Type);

        return underlyingDirectory.OpenDataStreamForWrite();
    }

    public bool Delete()
    {
        if (underlyingFile != null)
            return underlyingFile.Delete();

        if (underlyingDirectory != null)
            return underlyingDirectory.Delete(true);

        return false;
    }

    protected virtual void OnParentChanged(ParentChangedEventArgs args)
    {
        ParentChanged?.Invoke(this, args);
    }
}

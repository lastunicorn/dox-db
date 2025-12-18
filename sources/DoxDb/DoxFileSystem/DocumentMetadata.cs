namespace DustInTheWind.DoxDb.New;

public class DocumentMetadata
{
    private DocumentMetadata parent;

    public string TypeId { get; set; }

    /// <summary>
    /// Gets or sets the parent document metadata. This is null for root-level documents.
    /// </summary>
    public DocumentMetadata Parent
    {
        get => parent;
        set
        {
            DocumentMetadata oldParent = parent;
            if (oldParent != value)
            {
                parent = value;
                OnParentChanged(new ParentChangedEventArgs(oldParent, value));
            }
        }
    }

    public DocumentMetadataCollection Children { get; set; }

    public event EventHandler<ParentChangedEventArgs> ParentChanged;

    public DocumentMetadata()
    {
        Children = new DocumentMetadataCollection(this);
    }

    protected virtual void OnParentChanged(ParentChangedEventArgs e)
    {
        ParentChanged?.Invoke(this, e);
    }
}
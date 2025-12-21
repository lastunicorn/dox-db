namespace DustInTheWind.DoxDb;

public class DoxAttachment
{
    private DoxDocument parent;

    public event EventHandler<ParentChangedEventArgs> ParentChanged;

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

    protected virtual void OnParentChanged(ParentChangedEventArgs args)
    {
        ParentChanged?.Invoke(this, args);
    }
}
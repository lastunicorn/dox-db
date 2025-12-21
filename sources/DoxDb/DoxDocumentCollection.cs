using System.Collections;

namespace DustInTheWind.DoxDb;

public class DoxDocumentCollection : ICollection<DoxDocument>
{
    private readonly List<DoxDocument> items = [];
    private readonly DoxDatabase parentDatabase;
    private readonly DoxDocument parent;

    public DoxDocumentCollection(DoxDocument parent)
    {
        this.parent = parent ?? throw new ArgumentNullException(nameof(parent));
    }

    public DoxDocumentCollection(DoxDatabase parentDatabase)
    {
        this.parentDatabase = parentDatabase ?? throw new ArgumentNullException(nameof(parentDatabase));
    }

    public int Count => items.Count;

    public bool IsReadOnly => false;

    public DoxDocument this[int index]
    {
        get => items[index];
        set
        {
            DoxDocument oldItem = items[index];
            if (oldItem != null)
            {
                UnsubscribeFromParentChanged(oldItem);
                oldItem.Parent = null;
            }

            if (value != null && parent != null)
            {
                value.Parent = parent;
                SubscribeToParentChanged(value);
            }

            items[index] = value;
        }
    }

    public void Add(DoxDocument item)
    {
        if (item == null)
            return;

        if (parent != null)
            item.Parent = parent;

        SubscribeToParentChanged(item);
        items.Add(item);
    }

    public void Clear()
    {
        foreach (DoxDocument item in items)
        {
            if (item != null)
            {
                UnsubscribeFromParentChanged(item);
                item.Parent = null;
            }
        }

        items.Clear();
    }

    public bool Contains(DoxDocument item)
    {
        return items.Contains(item);
    }

    public void CopyTo(DoxDocument[] array, int arrayIndex)
    {
        items.CopyTo(array, arrayIndex);
    }

    public bool Remove(DoxDocument item)
    {
        bool removed = items.Remove(item);

        if (removed && item != null)
        {
            UnsubscribeFromParentChanged(item);
            item.Parent = null;
        }

        return removed;
    }

    public IEnumerator<DoxDocument> GetEnumerator()
    {
        return items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void SubscribeToParentChanged(DoxDocument item)
    {
        item.ParentChanged += HandleChildParentChanged;
    }

    private void UnsubscribeFromParentChanged(DoxDocument item)
    {
        item.ParentChanged -= HandleChildParentChanged;
    }

    private void HandleChildParentChanged(object sender, ParentChangedEventArgs e)
    {
        if (sender is DoxDocument child && e.NewParent != parent)
        {
            // The child's parent has changed to something other than our parent
            // Remove it from our collection without setting Parent to null (it's already changed)
            UnsubscribeFromParentChanged(child);
            items.Remove(child);
        }
    }
}
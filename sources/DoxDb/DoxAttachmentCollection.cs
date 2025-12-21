using System.Collections;

namespace DustInTheWind.DoxDb;

public class DoxAttachmentCollection : ICollection<DoxAttachment>
{
    private readonly List<DoxAttachment> items = [];
    private DoxDocument parent;

    public DoxAttachmentCollection(DoxDocument parent)
    {
        this.parent = parent ?? throw new ArgumentNullException(nameof(parent));
    }

    public int Count => items.Count;

    public bool IsReadOnly => false;

    public DoxAttachment this[int index]
    {
        get => items[index];
        set
        {
            DoxAttachment oldItem = items[index];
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

    public void Add(DoxAttachment item)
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
        foreach (DoxAttachment item in items)
        {
            if (item != null)
            {
                UnsubscribeFromParentChanged(item);
                item.Parent = null;
            }
        }

        items.Clear();
    }

    public bool Contains(DoxAttachment item)
    {
        return items.Contains(item);
    }

    public void CopyTo(DoxAttachment[] array, int arrayIndex)
    {
        items.CopyTo(array, arrayIndex);
    }

    public bool Remove(DoxAttachment item)
    {
        bool removed = items.Remove(item);

        if (removed && item != null)
        {
            UnsubscribeFromParentChanged(item);
            item.Parent = null;
        }

        return removed;
    }

    public IEnumerator<DoxAttachment> GetEnumerator()
    {
        return items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void SubscribeToParentChanged(DoxAttachment item)
    {
        item.ParentChanged += HandleChildParentChanged;
    }

    private void UnsubscribeFromParentChanged(DoxAttachment item)
    {
        item.ParentChanged -= HandleChildParentChanged;
    }

    private void HandleChildParentChanged(object sender, ParentChangedEventArgs e)
    {
        if (sender is DoxAttachment child && e.NewParent != parent)
        {
            // The child's parent has changed to something other than our parent
            // Remove it from our collection without setting Parent to null (it's already changed)
            UnsubscribeFromParentChanged(child);
            items.Remove(child);
        }
    }
}
using System.Collections;

namespace System.ComponentModel;

public class EventDescriptorCollection : ICollection, IEnumerable, IList
{
	private EventDescriptor[] events;

	private string[] namedSort;

	private IComparer comparer;

	private bool eventsOwned;

	private bool needSort;

	private int eventCount;

	private bool readOnly;

	public static readonly EventDescriptorCollection Empty;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public virtual EventDescriptor get_Item(int index)
	{
		return null;
	}

	int ICollection.Count => 0;

	object ICollection.SyncRoot => null;

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	bool IList.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	public EventDescriptorCollection(EventDescriptor[] events)
	{
	}

	public EventDescriptorCollection(EventDescriptor[] events, bool readOnly)
	{
	}

	public int Add(EventDescriptor value)
	{
		return 0;
	}

	public void Clear()
	{
	}

	public bool Contains(EventDescriptor value)
	{
		return false;
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	private void EnsureEventsOwned()
	{
	}

	private void EnsureSize(int sizeNeeded)
	{
	}

	public int IndexOf(EventDescriptor value)
	{
		return 0;
	}

	public void Insert(int index, EventDescriptor value)
	{
	}

	public void Remove(EventDescriptor value)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	protected void InternalSort(string[] names)
	{
	}

	protected void InternalSort(IComparer sorter)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	int IList.Add(object value)
	{
		return 0;
	}

	void IList.Clear()
	{
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	void IList.RemoveAt(int index)
	{
	}
}

using System.Collections.Generic;

namespace System.Collections.ObjectModel;

[Serializable]
public class Collection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	private IList<T> items;

	[NonSerialized]
	private object _syncRoot;

	public int Count => 0;

	protected IList<T> Items => null;

	// C# has no syntax for parameterized property 'Item'.
	public T get_Item(int index)
	{
		return default;
	}

	public void set_Item(int index, T value)
	{
	}

	bool ICollection<T>.IsReadOnly => false;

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

	public Collection()
	{
	}

	public Collection(IList<T> list)
	{
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public void CopyTo(T[] array, int index)
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	protected virtual void ClearItems()
	{
	}

	protected virtual void InsertItem(int index, T item)
	{
	}

	protected virtual void RemoveItem(int index)
	{
	}

	protected virtual void SetItem(int index, T item)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	int IList.Add(object value)
	{
		return 0;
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

	private static bool IsCompatibleObject(object value)
	{
		return false;
	}
}

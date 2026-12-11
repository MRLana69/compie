namespace System.Collections.Specialized;

[Serializable]
public class StringCollection : IList, ICollection, IEnumerable
{
	private ArrayList data;

	// C# has no syntax for parameterized property 'Item'.
	public string get_Item(int index)
	{
		return null;
	}

	public void set_Item(int index, string value)
	{
	}

	public int Count => 0;

	bool IList.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	public object SyncRoot => null;

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	public int Add(string value)
	{
		return 0;
	}

	public void Clear()
	{
	}

	public bool Contains(string value)
	{
		return false;
	}

	public void CopyTo(string[] array, int index)
	{
	}

	public int IndexOf(string value)
	{
		return 0;
	}

	public void Insert(int index, string value)
	{
	}

	public void Remove(string value)
	{
	}

	public void RemoveAt(int index)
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

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}

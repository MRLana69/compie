namespace System.Collections.Specialized;

[Serializable]
public class HybridDictionary : IDictionary, ICollection, IEnumerable
{
	private ListDictionary list;

	private Hashtable hashtable;

	private bool caseInsensitive;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(object key)
	{
		return null;
	}

	public void set_Item(object key, object value)
	{
	}

	private ListDictionary List => null;

	public int Count => 0;

	public ICollection Keys => null;

	public object SyncRoot => null;

	public ICollection Values => null;

	public HybridDictionary()
	{
	}

	public HybridDictionary(bool caseInsensitive)
	{
	}

	private void ChangeOver()
	{
	}

	public void Add(object key, object value)
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Remove(object key)
	{
	}
}

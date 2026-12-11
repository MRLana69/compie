namespace System.Collections;

[Serializable]
internal sealed class EmptyReadOnlyDictionaryInternal : IDictionary, ICollection, IEnumerable
{
	private sealed class NodeEnumerator : IDictionaryEnumerator, IEnumerator
	{
		public object Current => null;

		public object Key => null;

		public object Value => null;

		public DictionaryEntry Entry => default;

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public int Count => 0;

	public object SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(object key)
	{
		return null;
	}

	public void set_Item(object key, object value)
	{
	}

	public ICollection Keys => null;

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public void Add(object key, object value)
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	public void Remove(object key)
	{
	}
}

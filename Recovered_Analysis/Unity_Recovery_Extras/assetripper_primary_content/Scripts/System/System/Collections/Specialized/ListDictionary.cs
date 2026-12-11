namespace System.Collections.Specialized;

[Serializable]
public class ListDictionary : IDictionary, ICollection, IEnumerable
{
	private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private ListDictionary list;

		private DictionaryNode current;

		private int version;

		private bool start;

		public object Current => null;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public NodeEnumerator(ListDictionary list)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private class NodeKeyValueCollection : ICollection, IEnumerable
	{
		private class NodeKeyValueEnumerator : IEnumerator
		{
			private ListDictionary list;

			private DictionaryNode current;

			private int version;

			private bool isKeys;

			private bool start;

			public object Current => null;

			public NodeKeyValueEnumerator(ListDictionary list, bool isKeys)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		private ListDictionary list;

		private bool isKeys;

		int ICollection.Count => 0;

		object ICollection.SyncRoot => null;

		public NodeKeyValueCollection(ListDictionary list, bool isKeys)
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

	[Serializable]
	private class DictionaryNode
	{
		public object key;

		public object value;

		public DictionaryNode next;
	}

	private DictionaryNode head;

	private int version;

	private int count;

	private IComparer comparer;

	[NonSerialized]
	private object _syncRoot;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(object key)
	{
		return null;
	}

	public void set_Item(object key, object value)
	{
	}

	public int Count => 0;

	public ICollection Keys => null;

	public object SyncRoot => null;

	public ICollection Values => null;

	public ListDictionary()
	{
	}

	public ListDictionary(IComparer comparer)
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

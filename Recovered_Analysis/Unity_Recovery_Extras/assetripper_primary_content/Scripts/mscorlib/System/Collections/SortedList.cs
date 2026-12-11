namespace System.Collections;

[Serializable]
public class SortedList : IDictionary, ICollection, IEnumerable, ICloneable
{
	[Serializable]
	private class SyncSortedList : SortedList
	{
		private SortedList _list;

		private object _root;

		public override int Count => 0;

		public override object SyncRoot => null;

		// C# has no syntax for parameterized property 'Item'.
		public override object get_Item(object key)
		{
			return null;
		}

		public override void set_Item(object key, object value)
		{
		}

		public override int Capacity => 0;

		internal SyncSortedList(SortedList list)
		{
		}

		public override void Add(object key, object value)
		{
		}

		public override object Clone()
		{
			return null;
		}

		public override bool Contains(object key)
		{
			return false;
		}

		public override bool ContainsKey(object key)
		{
			return false;
		}

		public override bool ContainsValue(object key)
		{
			return false;
		}

		public override void CopyTo(Array array, int index)
		{
		}

		public override object GetByIndex(int index)
		{
			return null;
		}

		public override IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		public override object GetKey(int index)
		{
			return null;
		}

		public override IList GetKeyList()
		{
			return null;
		}

		public override IList GetValueList()
		{
			return null;
		}

		public override int IndexOfKey(object key)
		{
			return 0;
		}

		public override int IndexOfValue(object value)
		{
			return 0;
		}

		public override void RemoveAt(int index)
		{
		}

		public override void Remove(object key)
		{
		}
	}

	[Serializable]
	private class SortedListEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
	{
		private SortedList sortedList;

		private object key;

		private object value;

		private int index;

		private int startIndex;

		private int endIndex;

		private int version;

		private bool current;

		private int getObjectRetType;

		public virtual object Key => null;

		public virtual DictionaryEntry Entry => default;

		public virtual object Current => null;

		public virtual object Value => null;

		internal SortedListEnumerator(SortedList sortedList, int index, int count, int getObjRetType)
		{
		}

		public object Clone()
		{
			return null;
		}

		public virtual bool MoveNext()
		{
			return false;
		}

		public virtual void Reset()
		{
		}
	}

	[Serializable]
	private class KeyList : IList, ICollection, IEnumerable
	{
		private SortedList sortedList;

		public virtual int Count => 0;

		public virtual bool IsReadOnly => false;

		public virtual bool IsFixedSize => false;

		public virtual object SyncRoot => null;

		// C# has no syntax for parameterized property 'Item'.
		public virtual object get_Item(int index)
		{
			return null;
		}

		public virtual void set_Item(int index, object value)
		{
		}

		internal KeyList(SortedList sortedList)
		{
		}

		public virtual int Add(object key)
		{
			return 0;
		}

		public virtual void Clear()
		{
		}

		public virtual bool Contains(object key)
		{
			return false;
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual void Insert(int index, object value)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		public virtual int IndexOf(object key)
		{
			return 0;
		}

		public virtual void Remove(object key)
		{
		}

		public virtual void RemoveAt(int index)
		{
		}
	}

	[Serializable]
	private class ValueList : IList, ICollection, IEnumerable
	{
		private SortedList sortedList;

		public virtual int Count => 0;

		public virtual bool IsReadOnly => false;

		public virtual bool IsFixedSize => false;

		public virtual object SyncRoot => null;

		// C# has no syntax for parameterized property 'Item'.
		public virtual object get_Item(int index)
		{
			return null;
		}

		public virtual void set_Item(int index, object value)
		{
		}

		internal ValueList(SortedList sortedList)
		{
		}

		public virtual int Add(object key)
		{
			return 0;
		}

		public virtual void Clear()
		{
		}

		public virtual bool Contains(object value)
		{
			return false;
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual void Insert(int index, object value)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		public virtual int IndexOf(object value)
		{
			return 0;
		}

		public virtual void Remove(object value)
		{
		}

		public virtual void RemoveAt(int index)
		{
		}
	}

	internal class SortedListDebugView
	{
	}

	private object[] keys;

	private object[] values;

	private int _size;

	private int version;

	private IComparer comparer;

	private KeyList keyList;

	private ValueList valueList;

	[NonSerialized]
	private object _syncRoot;

	private const int _defaultCapacity = 16;

	private static object[] emptyArray;

	public virtual int Capacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual int Count => 0;

	public virtual ICollection Keys => null;

	public virtual ICollection Values => null;

	public virtual object SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	public virtual object get_Item(object key)
	{
		return null;
	}

	public virtual void set_Item(object key, object value)
	{
	}

	public SortedList()
	{
	}

	private void Init()
	{
	}

	public SortedList(int initialCapacity)
	{
	}

	public SortedList(IComparer comparer)
	{
	}

	public SortedList(IComparer comparer, int capacity)
	{
	}

	public virtual void Add(object key, object value)
	{
	}

	public virtual object Clone()
	{
		return null;
	}

	public virtual bool Contains(object key)
	{
		return false;
	}

	public virtual bool ContainsKey(object key)
	{
		return false;
	}

	public virtual bool ContainsValue(object value)
	{
		return false;
	}

	public virtual void CopyTo(Array array, int arrayIndex)
	{
	}

	private void EnsureCapacity(int min)
	{
	}

	public virtual object GetByIndex(int index)
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public virtual IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual object GetKey(int index)
	{
		return null;
	}

	public virtual IList GetKeyList()
	{
		return null;
	}

	public virtual IList GetValueList()
	{
		return null;
	}

	public virtual int IndexOfKey(object key)
	{
		return 0;
	}

	public virtual int IndexOfValue(object value)
	{
		return 0;
	}

	private void Insert(int index, object key, object value)
	{
	}

	public virtual void RemoveAt(int index)
	{
	}

	public virtual void Remove(object key)
	{
	}

	public static SortedList Synchronized(SortedList list)
	{
		return null;
	}
}

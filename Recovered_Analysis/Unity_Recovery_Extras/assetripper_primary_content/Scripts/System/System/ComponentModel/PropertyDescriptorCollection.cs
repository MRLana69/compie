using System.Collections;

namespace System.ComponentModel;

public class PropertyDescriptorCollection : ICollection, IEnumerable, IList, IDictionary
{
	private class PropertyDescriptorEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private PropertyDescriptorCollection owner;

		private int index;

		public object Current => null;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public PropertyDescriptorEnumerator(PropertyDescriptorCollection owner)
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

	public static readonly PropertyDescriptorCollection Empty;

	private IDictionary cachedFoundProperties;

	private bool cachedIgnoreCase;

	private PropertyDescriptor[] properties;

	private int propCount;

	private string[] namedSort;

	private IComparer comparer;

	private bool propsOwned;

	private bool needSort;

	private bool readOnly;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public virtual PropertyDescriptor get_Item(int index)
	{
		return null;
	}

	// C# has no syntax for parameterized property 'Item'.
	public virtual PropertyDescriptor get_Item(string name)
	{
		return null;
	}

	int ICollection.Count => 0;

	object ICollection.SyncRoot => null;

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object key)
	{
		return null;
	}

	void IDictionary.set_Item(object key, object value)
	{
	}

	ICollection IDictionary.Keys => null;

	bool IList.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	public PropertyDescriptorCollection(PropertyDescriptor[] properties)
	{
	}

	public PropertyDescriptorCollection(PropertyDescriptor[] properties, bool readOnly)
	{
	}

	public int Add(PropertyDescriptor value)
	{
		return 0;
	}

	public void Clear()
	{
	}

	public bool Contains(PropertyDescriptor value)
	{
		return false;
	}

	public void CopyTo(Array array, int index)
	{
	}

	private void EnsurePropsOwned()
	{
	}

	private void EnsureSize(int sizeNeeded)
	{
	}

	public virtual PropertyDescriptor Find(string name, bool ignoreCase)
	{
		return null;
	}

	public int IndexOf(PropertyDescriptor value)
	{
		return 0;
	}

	public void Insert(int index, PropertyDescriptor value)
	{
	}

	public void Remove(PropertyDescriptor value)
	{
	}

	public void RemoveAt(int index)
	{
	}

	protected void InternalSort(string[] names)
	{
	}

	protected void InternalSort(IComparer sorter)
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}

	void IDictionary.Add(object key, object value)
	{
	}

	bool IDictionary.Contains(object key)
	{
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return null;
	}

	void IDictionary.Remove(object key)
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

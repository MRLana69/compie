using System.Collections;

namespace System.ComponentModel;

public class AttributeCollection : ICollection, IEnumerable
{
	private struct AttributeEntry
	{
		public Type type;

		public int index;
	}

	public static readonly AttributeCollection Empty;

	private static Hashtable _defaultAttributes;

	private Attribute[] _attributes;

	private static object internalSyncObject;

	private AttributeEntry[] _foundAttributeTypes;

	private int _index;

	protected virtual Attribute[] Attributes => null;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public virtual Attribute get_Item(Type attributeType)
	{
		return null;
	}

	int ICollection.Count => 0;

	object ICollection.SyncRoot => null;

	public AttributeCollection(params Attribute[] attributes)
	{
	}

	public bool Contains(Attribute attribute)
	{
		return false;
	}

	protected Attribute GetDefaultAttribute(Type attributeType)
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	public void CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}

using System.Collections;

namespace System.Security.Cryptography;

public sealed class OidCollection : ICollection, IEnumerable
{
	private ArrayList m_list;

	// C# has no syntax for parameterized property 'Item'.
	public Oid get_Item(int index)
	{
		return null;
	}

	public int Count => 0;

	public object SyncRoot => null;

	public int Add(Oid oid)
	{
		return 0;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}
}

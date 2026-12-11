using System.Collections;

namespace System.Security.Cryptography.X509Certificates;

public sealed class X509ChainElementCollection : ICollection, IEnumerable
{
	private ArrayList _list;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public X509ChainElement get_Item(int index)
	{
		return null;
	}

	public object SyncRoot => null;

	internal X509ChainElementCollection()
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	internal void Add(X509Certificate2 certificate)
	{
	}

	internal void Clear()
	{
	}
}

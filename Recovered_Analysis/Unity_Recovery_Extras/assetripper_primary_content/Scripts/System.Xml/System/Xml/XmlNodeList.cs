using System.Collections;

namespace System.Xml;

public abstract class XmlNodeList : IEnumerable, IDisposable
{
	public abstract int Count { get; }

	// C# has no syntax for parameterized property 'ItemOf'.
	public virtual XmlNode get_ItemOf(int i)
	{
		return null;
	}

	public abstract XmlNode Item(int index);

	public abstract IEnumerator GetEnumerator();

	void IDisposable.Dispose()
	{
	}

	protected virtual void PrivateDisposeNodeList()
	{
	}
}

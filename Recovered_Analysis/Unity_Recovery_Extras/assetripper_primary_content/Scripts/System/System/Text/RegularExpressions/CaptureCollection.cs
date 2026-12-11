using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
public class CaptureCollection : ICollection, IEnumerable
{
	internal Group _group;

	internal int _capcount;

	internal Capture[] _captures;

	public object SyncRoot => null;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public Capture get_Item(int i)
	{
		return null;
	}

	public void CopyTo(Array array, int arrayIndex)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	internal Capture GetCapture(int i)
	{
		return null;
	}

	internal CaptureCollection()
	{
	}
}

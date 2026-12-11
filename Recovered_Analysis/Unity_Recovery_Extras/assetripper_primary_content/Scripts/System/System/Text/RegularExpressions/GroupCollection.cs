using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
public class GroupCollection : ICollection, IEnumerable
{
	internal Match _match;

	internal Hashtable _captureMap;

	internal Group[] _groups;

	public object SyncRoot => null;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public Group get_Item(int groupnum)
	{
		return null;
	}

	// C# has no syntax for parameterized property 'Item'.
	public Group get_Item(string groupname)
	{
		return null;
	}

	internal GroupCollection(Match match, Hashtable caps)
	{
	}

	internal Group GetGroup(int groupnum)
	{
		return null;
	}

	internal Group GetGroupImpl(int groupnum)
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

	internal GroupCollection()
	{
	}
}

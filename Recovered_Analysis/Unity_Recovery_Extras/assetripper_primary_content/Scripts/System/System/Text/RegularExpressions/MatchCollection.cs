using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
public class MatchCollection : ICollection, IEnumerable
{
	internal Regex _regex;

	internal ArrayList _matches;

	internal bool _done;

	internal string _input;

	internal int _beginning;

	internal int _length;

	internal int _startat;

	internal int _prevlen;

	private static int infinite;

	public int Count => 0;

	public object SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	public virtual Match get_Item(int i)
	{
		return null;
	}

	internal MatchCollection(Regex regex, string input, int beginning, int length, int startat)
	{
	}

	internal Match GetMatch(int i)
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

	internal MatchCollection()
	{
	}
}

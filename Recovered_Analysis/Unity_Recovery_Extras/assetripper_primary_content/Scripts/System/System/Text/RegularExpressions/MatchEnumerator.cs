using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
internal class MatchEnumerator : IEnumerator
{
	internal MatchCollection _matchcoll;

	internal Match _match;

	internal int _curindex;

	internal bool _done;

	public object Current => null;

	internal MatchEnumerator(MatchCollection matchcoll)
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

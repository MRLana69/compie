using System.Collections;

namespace System.Text.RegularExpressions;

internal class GroupEnumerator : IEnumerator
{
	internal GroupCollection _rgc;

	internal int _curindex;

	public object Current => null;

	public Capture Capture => null;

	internal GroupEnumerator(GroupCollection rgc)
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

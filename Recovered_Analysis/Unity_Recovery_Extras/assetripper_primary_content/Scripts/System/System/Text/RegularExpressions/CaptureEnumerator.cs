using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
internal class CaptureEnumerator : IEnumerator
{
	internal CaptureCollection _rcc;

	internal int _curindex;

	public object Current => null;

	public Capture Capture => null;

	internal CaptureEnumerator(CaptureCollection rcc)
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

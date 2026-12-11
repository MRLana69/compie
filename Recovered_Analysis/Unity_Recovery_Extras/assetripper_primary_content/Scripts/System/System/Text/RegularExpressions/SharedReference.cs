namespace System.Text.RegularExpressions;

internal sealed class SharedReference
{
	private WeakReference _ref;

	private int _locked;

	internal object Get()
	{
		return null;
	}

	internal void Cache(object obj)
	{
	}
}

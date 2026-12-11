namespace System.Text.RegularExpressions;

internal sealed class ExclusiveReference
{
	private RegexRunner _ref;

	private object _obj;

	private int _locked;

	internal object Get()
	{
		return null;
	}

	internal void Release(object obj)
	{
	}
}

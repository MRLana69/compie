namespace System.Collections;

internal sealed class LowLevelComparer : IComparer
{
	internal static readonly LowLevelComparer Default;

	private LowLevelComparer()
	{
	}

	public int Compare(object a, object b)
	{
		return 0;
	}
}

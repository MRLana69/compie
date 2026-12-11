namespace System;

internal struct ParamsArray
{
	private static readonly object[] oneArgArray;

	private static readonly object[] twoArgArray;

	private static readonly object[] threeArgArray;

	private readonly object arg0 = null;

	private readonly object arg1 = null;

	private readonly object arg2 = null;

	private readonly object[] args = null;

	public int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(int index)
	{
		return null;
	}

	public ParamsArray(object arg0)
	{
	}

	public ParamsArray(object arg0, object arg1)
	{
	}

	public ParamsArray(object arg0, object arg1, object arg2)
	{
	}

	public ParamsArray(object[] args)
	{
	}

	private object GetAtSlow(int index)
	{
		return null;
	}
}

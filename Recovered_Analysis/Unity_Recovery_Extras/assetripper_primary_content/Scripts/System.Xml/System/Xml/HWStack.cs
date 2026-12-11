namespace System.Xml;

internal class HWStack : ICloneable
{
	private object[] stack;

	private int growthRate;

	private int used;

	private int size;

	private int limit;

	// C# has no syntax for parameterized property 'Item'.
	internal object get_Item(int index)
	{
		return null;
	}

	internal void set_Item(int index, object value)
	{
	}

	internal int Length => 0;

	internal HWStack(int GrowthRate)
	{
	}

	internal HWStack(int GrowthRate, int limit)
	{
	}

	internal object Push()
	{
		return null;
	}

	internal object Pop()
	{
		return null;
	}

	internal object Peek()
	{
		return null;
	}

	internal void AddToTop(object o)
	{
	}

	private HWStack(object[] stack, int growthRate, int used, int size)
	{
	}

	public object Clone()
	{
		return null;
	}
}

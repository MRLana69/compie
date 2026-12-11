namespace System.Collections.Specialized;

public struct BitVector32
{
	private uint data;

	// C# has no syntax for parameterized property 'Item'.
	public bool get_Item(int bit)
	{
		return false;
	}

	public void set_Item(int bit, bool value)
	{
	}

	public static int CreateMask()
	{
		return 0;
	}

	public static int CreateMask(int previous)
	{
		return 0;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static string ToString(BitVector32 value)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}

public struct IntMask
{
	private int mask;

	// C# has no syntax for parameterized property 'Item'.
	public bool get_Item(int bit)
	{
		return false;
	}

	public void set_Item(int bit, bool value)
	{
	}

	public IntMask(int i)
	{
		mask = 0;
	}

	public static implicit operator int(IntMask i)
	{
		return 0;
	}

	public static implicit operator IntMask(int i)
	{
		return default;
	}
}

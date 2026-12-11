namespace System.Numerics;

internal static class BigIntegerCalculator
{
	private static int ReducerThreshold;

	private static int SquareThreshold;

	private static int AllocationThreshold;

	private static int MultiplyThreshold;

	public static uint[] Add(uint[] left, uint right)
	{
		return null;
	}

	public static uint[] Add(uint[] left, uint[] right)
	{
		return null;
	}

	private unsafe static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
	{
	}

	private unsafe static void AddSelf(uint* left, int leftLength, uint* right, int rightLength)
	{
	}

	public static uint[] Subtract(uint[] left, uint right)
	{
		return null;
	}

	public static uint[] Subtract(uint[] left, uint[] right)
	{
		return null;
	}

	private unsafe static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
	{
	}

	public static int Compare(uint[] left, uint[] right)
	{
		return 0;
	}

	public static uint[] Square(uint[] value)
	{
		return null;
	}

	private unsafe static void Square(uint* value, int valueLength, uint* bits, int bitsLength)
	{
	}

	public static uint[] Multiply(uint[] left, uint right)
	{
		return null;
	}

	public static uint[] Multiply(uint[] left, uint[] right)
	{
		return null;
	}

	private unsafe static void Multiply(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
	{
	}

	private unsafe static void SubtractCore(uint* left, int leftLength, uint* right, int rightLength, uint* core, int coreLength)
	{
	}
}

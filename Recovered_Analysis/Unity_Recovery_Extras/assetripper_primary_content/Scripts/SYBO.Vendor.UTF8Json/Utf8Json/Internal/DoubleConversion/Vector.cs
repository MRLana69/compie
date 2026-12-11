namespace Utf8Json.Internal.DoubleConversion;

internal struct Vector(byte[] bytes, int start, int length)
{
	public readonly byte[] bytes = null;

	public readonly int start = 0;

	public readonly int _length = 0;

	// C# has no syntax for parameterized property 'Item'.
	public byte get_Item(int i)
	{
		return 0;
	}

	public int length()
	{
		return 0;
	}

	public Vector SubVector(int from, int to)
	{
		return default;
	}
}

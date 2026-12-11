namespace Newtonsoft.Json.Utilities;

internal readonly struct StringReference
{
	private readonly char[] _chars = null;

	private readonly int _startIndex = 0;

	private readonly int _length = 0;

	// C# has no syntax for parameterized property 'Item'.
	public char get_Item(int i)
	{
		return '\0';
	}

	public char[] Chars => null;

	public int StartIndex => 0;

	public int Length => 0;

	public StringReference(char[] chars, int startIndex, int length)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

namespace System;

internal struct DTSubString
{
	internal string s;

	internal int index;

	internal int length;

	internal DTSubStringType type;

	internal int value;

	// C# has no syntax for parameterized property 'Item'.
	internal char get_Item(int relativeIndex)
	{
		return '\0';
	}
}

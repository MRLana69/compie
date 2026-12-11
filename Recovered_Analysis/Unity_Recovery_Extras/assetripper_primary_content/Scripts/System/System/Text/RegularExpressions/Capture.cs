namespace System.Text.RegularExpressions;

[Serializable]
public class Capture
{
	internal string _text;

	internal int _index;

	internal int _length;

	public int Index => 0;

	public int Length => 0;

	public string Value => null;

	internal Capture(string text, int i, int l)
	{
	}

	public override string ToString()
	{
		return null;
	}

	internal string GetOriginalString()
	{
		return null;
	}

	internal string GetLeftSubstring()
	{
		return null;
	}

	internal string GetRightSubstring()
	{
		return null;
	}

	internal Capture()
	{
	}
}

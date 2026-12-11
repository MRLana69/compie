using System.Globalization;

namespace System.Text.RegularExpressions;

internal sealed class RegexBoyerMoore
{
	internal int[] _positive;

	internal int[] _negativeASCII;

	internal int[][] _negativeUnicode;

	internal string _pattern;

	internal int _lowASCII;

	internal int _highASCII;

	internal bool _rightToLeft;

	internal bool _caseInsensitive;

	internal CultureInfo _culture;

	internal const int infinite = int.MaxValue;

	internal RegexBoyerMoore(string pattern, bool caseInsensitive, bool rightToLeft, CultureInfo culture)
	{
	}

	private bool MatchPattern(string text, int index)
	{
		return false;
	}

	internal bool IsMatch(string text, int index, int beglimit, int endlimit)
	{
		return false;
	}

	internal int Scan(string text, int index, int beglimit, int endlimit)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}

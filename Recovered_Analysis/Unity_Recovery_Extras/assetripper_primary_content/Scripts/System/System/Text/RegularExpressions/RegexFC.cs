using System.Globalization;

namespace System.Text.RegularExpressions;

internal sealed class RegexFC
{
	internal RegexCharClass _cc;

	internal bool _nullable;

	internal bool _caseInsensitive;

	internal RegexFC(bool nullable)
	{
	}

	internal RegexFC(char ch, bool not, bool nullable, bool caseInsensitive)
	{
	}

	internal RegexFC(string charClass, bool nullable, bool caseInsensitive)
	{
	}

	internal bool AddFC(RegexFC fc, bool concatenate)
	{
		return false;
	}

	internal string GetFirstChars(CultureInfo culture)
	{
		return null;
	}

	internal bool IsCaseInsensitive()
	{
		return false;
	}
}

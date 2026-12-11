namespace System.Text.RegularExpressions;

internal sealed class RegexPrefix
{
	internal string _prefix;

	internal bool _caseInsensitive;

	internal static RegexPrefix _empty;

	internal string Prefix => null;

	internal bool CaseInsensitive => false;

	internal static RegexPrefix Empty => null;

	internal RegexPrefix(string prefix, bool ci)
	{
	}
}

using System.Collections;
using System.Collections.Generic;

namespace System.Text.RegularExpressions;

internal sealed class RegexReplacement
{
	internal string _rep;

	internal List<string> _strings;

	internal List<int> _rules;

	internal string Pattern => null;

	internal RegexReplacement(string rep, RegexNode concat, Hashtable _caps)
	{
	}

	private void ReplacementImpl(StringBuilder sb, Match match)
	{
	}

	private void ReplacementImplRTL(List<string> al, Match match)
	{
	}

	internal string Replace(Regex regex, string input, int count, int startat)
	{
		return null;
	}

	internal static string Replace(MatchEvaluator evaluator, Regex regex, string input, int count, int startat)
	{
		return null;
	}
}

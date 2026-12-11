using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class AuthenticationHeaderValue : ICloneable
{
	public string Parameter { get; private set; }

	public string Scheme { get; private set; }

	public AuthenticationHeaderValue(string scheme, string parameter)
	{
	}

	private AuthenticationHeaderValue()
	{
	}

	object ICloneable.Clone()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool TryParse(string input, out AuthenticationHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	internal static bool TryParse(string input, int minimalCount, out List<AuthenticationHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out AuthenticationHeaderValue parsedValue, out Token t)
	{
		parsedValue = null;
		t = default;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

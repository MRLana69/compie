using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class StringWithQualityHeaderValue : ICloneable
{
	public double? Quality { get; private set; }

	public string Value { get; private set; }

	private StringWithQualityHeaderValue()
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

	internal static bool TryParse(string input, int minimalCount, out List<StringWithQualityHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out StringWithQualityHeaderValue parsedValue, out Token t)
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

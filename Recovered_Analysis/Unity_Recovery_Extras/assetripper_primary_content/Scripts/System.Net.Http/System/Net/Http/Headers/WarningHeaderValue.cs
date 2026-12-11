using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class WarningHeaderValue : ICloneable
{
	public string Agent { get; private set; }

	public int Code { get; private set; }

	public DateTimeOffset? Date { get; private set; }

	public string Text { get; private set; }

	private WarningHeaderValue()
	{
	}

	private static bool IsCodeValid(int code)
	{
		return false;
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

	internal static bool TryParse(string input, int minimalCount, out List<WarningHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out WarningHeaderValue parsedValue, out Token t)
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

using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class NameValueWithParametersHeaderValue : NameValueHeaderValue, ICloneable
{
	private List<NameValueHeaderValue> parameters;

	public ICollection<NameValueHeaderValue> Parameters => null;

	protected NameValueWithParametersHeaderValue(NameValueWithParametersHeaderValue source)
		: base(null, null)
	{
	}

	private NameValueWithParametersHeaderValue()
		: base(null, null)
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

	public override string ToString()
	{
		return null;
	}

	internal static bool TryParse(string input, int minimalCount, out List<NameValueWithParametersHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out NameValueWithParametersHeaderValue parsedValue, out Token t)
	{
		parsedValue = null;
		t = default;
		return false;
	}
}

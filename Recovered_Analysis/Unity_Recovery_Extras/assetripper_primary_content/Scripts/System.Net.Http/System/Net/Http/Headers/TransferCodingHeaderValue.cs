using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class TransferCodingHeaderValue : ICloneable
{
	internal string value;

	internal List<NameValueHeaderValue> parameters;

	public ICollection<NameValueHeaderValue> Parameters => null;

	public string Value => null;

	protected TransferCodingHeaderValue(TransferCodingHeaderValue source)
	{
	}

	internal TransferCodingHeaderValue()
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

	internal static bool TryParse(string input, int minimalCount, out List<TransferCodingHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out TransferCodingHeaderValue parsedValue, out Token t)
	{
		parsedValue = null;
		t = default;
		return false;
	}
}

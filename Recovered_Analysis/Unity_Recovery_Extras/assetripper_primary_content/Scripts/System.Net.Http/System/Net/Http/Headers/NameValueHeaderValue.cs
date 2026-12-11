using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class NameValueHeaderValue : ICloneable
{
	internal string value;

	public string Name { get; internal set; }

	public string Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public NameValueHeaderValue(string name, string value)
	{
	}

	protected internal NameValueHeaderValue(NameValueHeaderValue source)
	{
	}

	internal NameValueHeaderValue()
	{
	}

	internal static NameValueHeaderValue Create(string name, string value)
	{
		return null;
	}

	object ICloneable.Clone()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	internal static bool TryParsePragma(string input, int minimalCount, out List<NameValueHeaderValue> result)
	{
		result = null;
		return false;
	}

	internal static bool TryParseParameters(Lexer lexer, out List<NameValueHeaderValue> result, out Token t)
	{
		result = null;
		t = default;
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	private static bool TryParseElement(Lexer lexer, out NameValueHeaderValue parsedValue, out Token t)
	{
		parsedValue = null;
		t = default;
		return false;
	}
}

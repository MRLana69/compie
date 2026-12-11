using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class EntityTagHeaderValue : ICloneable
{
	private static readonly EntityTagHeaderValue any;

	public bool IsWeak { get; internal set; }

	public string Tag { get; internal set; }

	internal EntityTagHeaderValue()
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

	public static bool TryParse(string input, out EntityTagHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out EntityTagHeaderValue parsedValue, out Token t)
	{
		parsedValue = null;
		t = default;
		return false;
	}

	internal static bool TryParse(string input, int minimalCount, out List<EntityTagHeaderValue> result)
	{
		result = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

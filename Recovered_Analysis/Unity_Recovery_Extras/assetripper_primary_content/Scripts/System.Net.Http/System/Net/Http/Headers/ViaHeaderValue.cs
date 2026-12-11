using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class ViaHeaderValue : ICloneable
{
	public string Comment { get; private set; }

	public string ProtocolName { get; private set; }

	public string ProtocolVersion { get; private set; }

	public string ReceivedBy { get; private set; }

	private ViaHeaderValue()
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

	internal static bool TryParse(string input, int minimalCount, out List<ViaHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out ViaHeaderValue parsedValue, out Token t)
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

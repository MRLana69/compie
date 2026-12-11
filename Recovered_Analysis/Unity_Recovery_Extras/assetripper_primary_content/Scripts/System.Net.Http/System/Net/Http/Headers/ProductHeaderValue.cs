using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class ProductHeaderValue : ICloneable
{
	public string Name { get; internal set; }

	public string Version { get; internal set; }

	public ProductHeaderValue(string name)
	{
	}

	public ProductHeaderValue(string name, string version)
	{
	}

	internal ProductHeaderValue()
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

	internal static bool TryParse(string input, int minimalCount, out List<ProductHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out ProductHeaderValue parsedValue, out Token t)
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

using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class ProductInfoHeaderValue : ICloneable
{
	public string Comment { get; private set; }

	public ProductHeaderValue Product { get; private set; }

	public ProductInfoHeaderValue(ProductHeaderValue product)
	{
	}

	public ProductInfoHeaderValue(string productName, string productVersion)
	{
	}

	private ProductInfoHeaderValue()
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

	internal static bool TryParse(string input, int minimalCount, out List<ProductInfoHeaderValue> result)
	{
		result = null;
		return false;
	}

	private static bool TryParseElement(Lexer lexer, out ProductInfoHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

using System.Collections.Generic;

namespace System.Net.Http.Headers;

public sealed class MediaTypeWithQualityHeaderValue : MediaTypeHeaderValue
{
	private MediaTypeWithQualityHeaderValue()
		: base((string)null)
	{
	}

	private static bool TryParseElement(Lexer lexer, out MediaTypeWithQualityHeaderValue parsedValue, out Token t)
	{
		parsedValue = null;
		t = default;
		return false;
	}

	internal static bool TryParse(string input, int minimalCount, out List<MediaTypeWithQualityHeaderValue> result)
	{
		result = null;
		return false;
	}
}

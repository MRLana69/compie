using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class MediaTypeHeaderValue : ICloneable
{
	internal List<NameValueHeaderValue> parameters;

	internal string media_type;

	public string CharSet
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string MediaType
	{
		set
		{
		}
	}

	public ICollection<NameValueHeaderValue> Parameters => null;

	public MediaTypeHeaderValue(string mediaType)
	{
	}

	protected MediaTypeHeaderValue(MediaTypeHeaderValue source)
	{
	}

	internal MediaTypeHeaderValue()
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

	public static bool TryParse(string input, out MediaTypeHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	internal static Token? TryParseMediaType(Lexer lexer, out string media)
	{
		media = null;
		return null;
	}
}

using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class ContentDispositionHeaderValue : ICloneable
{
	private string dispositionType;

	private List<NameValueHeaderValue> parameters;

	public ICollection<NameValueHeaderValue> Parameters => null;

	private ContentDispositionHeaderValue()
	{
	}

	protected ContentDispositionHeaderValue(ContentDispositionHeaderValue source)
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

	public static bool TryParse(string input, out ContentDispositionHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}
}

namespace System.Net.Http.Headers;

public class ContentRangeHeaderValue : ICloneable
{
	private string unit;

	public long? From { get; private set; }

	public long? Length { get; private set; }

	public long? To { get; private set; }

	public string Unit => null;

	private ContentRangeHeaderValue()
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

	public static bool TryParse(string input, out ContentRangeHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

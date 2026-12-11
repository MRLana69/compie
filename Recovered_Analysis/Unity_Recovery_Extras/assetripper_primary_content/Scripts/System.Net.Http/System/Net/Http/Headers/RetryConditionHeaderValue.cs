namespace System.Net.Http.Headers;

public class RetryConditionHeaderValue : ICloneable
{
	public DateTimeOffset? Date { get; private set; }

	public TimeSpan? Delta { get; private set; }

	public RetryConditionHeaderValue(DateTimeOffset date)
	{
	}

	public RetryConditionHeaderValue(TimeSpan delta)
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

	public static bool TryParse(string input, out RetryConditionHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

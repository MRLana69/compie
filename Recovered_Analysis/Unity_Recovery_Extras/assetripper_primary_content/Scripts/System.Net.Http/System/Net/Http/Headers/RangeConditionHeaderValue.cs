namespace System.Net.Http.Headers;

public class RangeConditionHeaderValue : ICloneable
{
	public DateTimeOffset? Date { get; private set; }

	public EntityTagHeaderValue EntityTag { get; private set; }

	public RangeConditionHeaderValue(DateTimeOffset date)
	{
	}

	public RangeConditionHeaderValue(EntityTagHeaderValue entityTag)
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

	public static bool TryParse(string input, out RangeConditionHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

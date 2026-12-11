namespace System.Net.Http.Headers;

public class RangeItemHeaderValue : ICloneable
{
	public long? From { get; private set; }

	public long? To { get; private set; }

	public RangeItemHeaderValue(long? from, long? to)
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
}

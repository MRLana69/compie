using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class RangeHeaderValue : ICloneable
{
	private List<RangeItemHeaderValue> ranges;

	private string unit;

	public ICollection<RangeItemHeaderValue> Ranges => null;

	public string Unit => null;

	public RangeHeaderValue()
	{
	}

	private RangeHeaderValue(RangeHeaderValue source)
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

	public static bool TryParse(string input, out RangeHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

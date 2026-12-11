public class IntRange : Range<int>
{
	public IntRange(int min, int max)
		: base(0, 0)
	{
	}

	public override bool IsValueWithinRange(int value)
	{
		return false;
	}
}

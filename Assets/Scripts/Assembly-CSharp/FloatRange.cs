public class FloatRange : Range<float>
{
	public FloatRange(float min, float max)
		: base(0f, 0f)
	{
	}

	public override bool IsValueWithinRange(float value)
	{
		return false;
	}
}

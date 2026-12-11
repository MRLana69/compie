namespace Utf8Json.Internal.DoubleConversion;

internal struct DiyFp(ulong significand, int exponent)
{
	public ulong f = 0uL;

	public int e = 0;

	public void Subtract(ref DiyFp other)
	{
	}

	public static DiyFp Minus(ref DiyFp a, ref DiyFp b)
	{
		return default;
	}

	public void Multiply(ref DiyFp other)
	{
	}

	public static DiyFp Times(ref DiyFp a, ref DiyFp b)
	{
		return default;
	}

	public void Normalize()
	{
	}

	public static DiyFp Normalize(ref DiyFp a)
	{
		return default;
	}
}

namespace Utf8Json.Internal.DoubleConversion;

internal struct Double
{
	private ulong d64_ = 0uL;

	public Double(double d)
	{
	}

	public Double(DiyFp d)
	{
	}

	public DiyFp AsDiyFp()
	{
		return default;
	}

	public DiyFp AsNormalizedDiyFp()
	{
		return default;
	}

	public ulong AsUint64()
	{
		return 0uL;
	}

	public double NextDouble()
	{
		return 0.0;
	}

	public double PreviousDouble()
	{
		return 0.0;
	}

	public int Exponent()
	{
		return 0;
	}

	public ulong Significand()
	{
		return 0uL;
	}

	public bool IsDenormal()
	{
		return false;
	}

	public bool IsSpecial()
	{
		return false;
	}

	public bool IsNan()
	{
		return false;
	}

	public bool IsInfinite()
	{
		return false;
	}

	public int Sign()
	{
		return 0;
	}

	public void NormalizedBoundaries(out DiyFp out_m_minus, out DiyFp out_m_plus)
	{
		out_m_minus = default;
		out_m_plus = default;
	}

	public bool LowerBoundaryIsCloser()
	{
		return false;
	}

	public double value()
	{
		return 0.0;
	}

	public static int SignificandSizeForOrderOfMagnitude(int order)
	{
		return 0;
	}

	public static double Infinity()
	{
		return 0.0;
	}

	public static ulong DiyFpToUint64(DiyFp diy_fp)
	{
		return 0uL;
	}
}

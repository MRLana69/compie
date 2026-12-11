namespace Utf8Json.Internal.DoubleConversion;

internal struct Single(float f)
{
	private uint d32_ = 0u;

	public DiyFp AsDiyFp()
	{
		return default;
	}

	public uint AsUint32()
	{
		return 0u;
	}

	public int Exponent()
	{
		return 0;
	}

	public uint Significand()
	{
		return 0u;
	}

	public bool IsDenormal()
	{
		return false;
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
}

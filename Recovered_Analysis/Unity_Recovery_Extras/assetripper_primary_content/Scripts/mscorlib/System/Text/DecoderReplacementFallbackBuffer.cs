namespace System.Text;

public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
{
	private string strDefault;

	private int fallbackCount;

	private int fallbackIndex;

	public override int Remaining => 0;

	public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback)
	{
	}

	public override bool Fallback(byte[] bytesUnknown, int index)
	{
		return false;
	}

	public override char GetNextChar()
	{
		return '\0';
	}

	public override void Reset()
	{
	}

	internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
	{
		return 0;
	}
}

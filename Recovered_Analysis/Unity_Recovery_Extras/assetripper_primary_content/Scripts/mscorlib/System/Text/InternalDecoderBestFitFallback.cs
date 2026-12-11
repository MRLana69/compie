namespace System.Text;

[Serializable]
internal sealed class InternalDecoderBestFitFallback : DecoderFallback
{
	internal Encoding encoding;

	internal char[] arrayBestFit;

	internal char cReplacement;

	public override int MaxCharCount => 0;

	internal InternalDecoderBestFitFallback(Encoding encoding)
	{
	}

	public override DecoderFallbackBuffer CreateFallbackBuffer()
	{
		return null;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

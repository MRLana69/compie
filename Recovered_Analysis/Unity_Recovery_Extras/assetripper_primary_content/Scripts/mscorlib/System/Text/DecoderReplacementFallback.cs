namespace System.Text;

[Serializable]
public sealed class DecoderReplacementFallback : DecoderFallback
{
	private string strDefault;

	public string DefaultString => null;

	public override int MaxCharCount => 0;

	public DecoderReplacementFallback()
	{
	}

	public DecoderReplacementFallback(string replacement)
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

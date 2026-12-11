namespace System.Text;

[Serializable]
public sealed class EncoderReplacementFallback : EncoderFallback
{
	private string strDefault;

	public string DefaultString => null;

	public override int MaxCharCount => 0;

	public EncoderReplacementFallback()
	{
	}

	public EncoderReplacementFallback(string replacement)
	{
	}

	public override EncoderFallbackBuffer CreateFallbackBuffer()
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

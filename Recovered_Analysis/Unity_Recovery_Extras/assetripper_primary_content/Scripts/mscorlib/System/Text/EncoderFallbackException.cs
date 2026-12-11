using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
public sealed class EncoderFallbackException : ArgumentException
{
	private char charUnknown;

	private char charUnknownHigh;

	private char charUnknownLow;

	private int index;

	public EncoderFallbackException()
	{
	}

	internal EncoderFallbackException(SerializationInfo info, StreamingContext context)
	{
	}

	internal EncoderFallbackException(string message, char charUnknown, int index)
	{
	}

	internal EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index)
	{
	}
}

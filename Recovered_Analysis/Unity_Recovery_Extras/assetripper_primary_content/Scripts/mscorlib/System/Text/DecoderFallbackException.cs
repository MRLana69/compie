using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
public sealed class DecoderFallbackException : ArgumentException
{
	private byte[] bytesUnknown;

	private int index;

	public DecoderFallbackException()
	{
	}

	internal DecoderFallbackException(SerializationInfo info, StreamingContext context)
	{
	}

	public DecoderFallbackException(string message, byte[] bytesUnknown, int index)
	{
	}
}

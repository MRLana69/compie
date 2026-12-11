using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
public abstract class Decoder
{
	internal DecoderFallback m_fallback;

	[NonSerialized]
	internal DecoderFallbackBuffer m_fallbackBuffer;

	public DecoderFallback Fallback => null;

	public DecoderFallbackBuffer FallbackBuffer => null;

	internal bool InternalHasFallbackBuffer => false;

	internal void SerializeDecoder(SerializationInfo info)
	{
	}

	public virtual void Reset()
	{
	}

	public abstract int GetCharCount(byte[] bytes, int index, int count);

	public virtual int GetCharCount(byte[] bytes, int index, int count, bool flush)
	{
		return 0;
	}

	public unsafe virtual int GetCharCount(byte* bytes, int count, bool flush)
	{
		return 0;
	}

	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	public virtual int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush)
	{
		return 0;
	}

	public unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush)
	{
		return 0;
	}

	public virtual void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
	{
		bytesUsed = default;
		charsUsed = default;
		completed = default;
	}

	public unsafe virtual void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
	{
		bytesUsed = default;
		charsUsed = default;
		completed = default;
	}
}

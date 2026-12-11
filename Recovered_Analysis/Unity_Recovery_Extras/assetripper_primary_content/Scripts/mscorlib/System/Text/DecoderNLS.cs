using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
internal class DecoderNLS : Decoder, ISerializable
{
	protected Encoding m_encoding;

	[NonSerialized]
	protected bool m_mustFlush;

	[NonSerialized]
	internal bool m_throwOnOverflow;

	[NonSerialized]
	internal int m_bytesUsed;

	public bool MustFlush => false;

	internal virtual bool HasState => false;

	internal DecoderNLS(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal DecoderNLS(Encoding encoding)
	{
	}

	internal DecoderNLS()
	{
	}

	public override void Reset()
	{
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
	{
		return 0;
	}

	public override int GetCharCount(byte[] bytes, int index, int count, bool flush)
	{
		return 0;
	}

	public unsafe override int GetCharCount(byte* bytes, int count, bool flush)
	{
		return 0;
	}

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
	{
		return 0;
	}

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush)
	{
		return 0;
	}

	public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush)
	{
		return 0;
	}

	public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
	{
		bytesUsed = default;
		charsUsed = default;
		completed = default;
	}

	public unsafe override void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
	{
		bytesUsed = default;
		charsUsed = default;
		completed = default;
	}

	internal void ClearMustFlush()
	{
	}
}

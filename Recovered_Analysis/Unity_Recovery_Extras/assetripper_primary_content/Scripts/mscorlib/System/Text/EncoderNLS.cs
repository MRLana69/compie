using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
internal class EncoderNLS : Encoder, ISerializable
{
	internal char charLeftOver;

	protected Encoding m_encoding;

	[NonSerialized]
	protected bool m_mustFlush;

	[NonSerialized]
	internal bool m_throwOnOverflow;

	[NonSerialized]
	internal int m_charsUsed;

	public Encoding Encoding => null;

	public bool MustFlush => false;

	internal virtual bool HasState => false;

	internal EncoderNLS(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal EncoderNLS(Encoding encoding)
	{
	}

	internal EncoderNLS()
	{
	}

	public override void Reset()
	{
	}

	public override int GetByteCount(char[] chars, int index, int count, bool flush)
	{
		return 0;
	}

	public unsafe override int GetByteCount(char* chars, int count, bool flush)
	{
		return 0;
	}

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush)
	{
		return 0;
	}

	public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush)
	{
		return 0;
	}

	public override void Convert(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed)
	{
		charsUsed = default;
		bytesUsed = default;
		completed = default;
	}

	public unsafe override void Convert(char* chars, int charCount, byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed)
	{
		charsUsed = default;
		bytesUsed = default;
		completed = default;
	}

	internal void ClearMustFlush()
	{
	}
}

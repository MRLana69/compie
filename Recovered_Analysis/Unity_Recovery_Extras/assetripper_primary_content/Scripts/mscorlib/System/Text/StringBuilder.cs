using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
[StructLayout((LayoutKind)0)]
public sealed class StringBuilder : ISerializable
{
	internal char[] m_ChunkChars;

	internal StringBuilder m_ChunkPrevious;

	internal int m_ChunkLength;

	internal int m_ChunkOffset;

	internal int m_MaxCapacity;

	internal const int DefaultCapacity = 16;

	private const string CapacityField = "Capacity";

	private const string MaxCapacityField = "m_MaxCapacity";

	private const string StringValueField = "m_StringValue";

	private const string ThreadIDField = "m_currentThread";

	internal const int MaxChunkSize = 8000;

	public int Capacity => 0;

	public int MaxCapacity => 0;

	public int Length
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	// C# has no syntax for parameterized property 'Chars'.
	public char get_Chars(int index)
	{
		return '\0';
	}

	public void set_Chars(int index, char value)
	{
	}

	public StringBuilder()
	{
	}

	public StringBuilder(int capacity)
	{
	}

	public StringBuilder(string value)
	{
	}

	public StringBuilder(string value, int capacity)
	{
	}

	public StringBuilder(string value, int startIndex, int length, int capacity)
	{
	}

	private StringBuilder(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(int startIndex, int length)
	{
		return null;
	}

	public StringBuilder Clear()
	{
		return null;
	}

	public StringBuilder Append(char value, int repeatCount)
	{
		return null;
	}

	public StringBuilder Append(char[] value, int startIndex, int charCount)
	{
		return null;
	}

	public StringBuilder Append(string value)
	{
		return null;
	}

	private void AppendHelper(string value)
	{
	}

	public StringBuilder Append(string value, int startIndex, int count)
	{
		return null;
	}

	public StringBuilder AppendLine()
	{
		return null;
	}

	public StringBuilder AppendLine(string value)
	{
		return null;
	}

	public StringBuilder Insert(int index, string value, int count)
	{
		return null;
	}

	public StringBuilder Remove(int startIndex, int length)
	{
		return null;
	}

	public StringBuilder Append(byte value)
	{
		return null;
	}

	public StringBuilder Append(char value)
	{
		return null;
	}

	public StringBuilder Append(int value)
	{
		return null;
	}

	public StringBuilder Append(long value)
	{
		return null;
	}

	public StringBuilder Append(object value)
	{
		return null;
	}

	public StringBuilder Append(char[] value)
	{
		return null;
	}

	public StringBuilder Insert(int index, string value)
	{
		return null;
	}

	public StringBuilder Insert(int index, char value)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, object arg0)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, object arg0, object arg1)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, params object[] args)
	{
		return null;
	}

	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0)
	{
		return null;
	}

	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0, object arg1)
	{
		return null;
	}

	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public StringBuilder AppendFormat(IFormatProvider provider, string format, params object[] args)
	{
		return null;
	}

	private static void FormatError()
	{
	}

	internal StringBuilder AppendFormatHelper(IFormatProvider provider, string format, ParamsArray args)
	{
		return null;
	}

	public StringBuilder Replace(string oldValue, string newValue)
	{
		return null;
	}

	public StringBuilder Replace(string oldValue, string newValue, int startIndex, int count)
	{
		return null;
	}

	public unsafe StringBuilder Append(char* value, int valueCount)
	{
		return null;
	}

	private unsafe void Insert(int index, char* value, int valueCount)
	{
	}

	private void ReplaceAllInChunk(int[] replacements, int replacementsCount, StringBuilder sourceChunk, int removeCount, string value)
	{
	}

	private bool StartsWith(StringBuilder chunk, int indexInChunk, int count, string value)
	{
		return false;
	}

	private unsafe void ReplaceInPlaceAtChunk(ref StringBuilder chunk, ref int indexInChunk, char* value, int count)
	{
	}

	private unsafe static void ThreadSafeCopy(char* sourcePtr, char[] destination, int destinationIndex, int count)
	{
	}

	private static void ThreadSafeCopy(char[] source, int sourceIndex, char[] destination, int destinationIndex, int count)
	{
	}

	private StringBuilder FindChunkForIndex(int index)
	{
		return null;
	}

	private StringBuilder Next(StringBuilder chunk)
	{
		return null;
	}

	private void ExpandByABlock(int minBlockCharCount)
	{
	}

	private StringBuilder(StringBuilder from)
	{
	}

	private void MakeRoom(int index, int count, out StringBuilder chunk, out int indexInChunk, bool doneMoveFollowingChars)
	{
		chunk = null;
		indexInChunk = default;
	}

	private StringBuilder(int size, int maxCapacity, StringBuilder previousBlock)
	{
	}

	private void Remove(int startIndex, int count, out StringBuilder chunk, out int indexInChunk)
	{
		chunk = null;
		indexInChunk = default;
	}
}

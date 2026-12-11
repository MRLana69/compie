using System.Runtime.Serialization;

namespace System;

[Serializable]
public struct IntPtr : ISerializable
{
	private unsafe void* m_value = null;

	public static readonly IntPtr Zero;

	public static int Size => 0;

	public unsafe IntPtr(int value)
	{
	}

	public unsafe IntPtr(long value)
	{
	}

	public unsafe IntPtr(void* value)
	{
	}

	private unsafe IntPtr(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public int ToInt32()
	{
		return 0;
	}

	public long ToInt64()
	{
		return 0L;
	}

	public unsafe void* ToPointer()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format)
	{
		return null;
	}

	public static bool operator ==(IntPtr value1, IntPtr value2)
	{
		return false;
	}

	public static bool operator !=(IntPtr value1, IntPtr value2)
	{
		return false;
	}

	public static explicit operator IntPtr(int value)
	{
		return (IntPtr)0;
	}

	public static explicit operator IntPtr(long value)
	{
		return (IntPtr)0;
	}

	public unsafe static explicit operator IntPtr(void* value)
	{
		return (IntPtr)0;
	}

	public static explicit operator int(IntPtr value)
	{
		return 0;
	}

	public unsafe static explicit operator void*(IntPtr value)
	{
		return null;
	}

	internal bool IsNull()
	{
		return false;
	}
}

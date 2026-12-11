using System.Runtime.Serialization;

namespace System;

[Serializable]
public unsafe struct UIntPtr(uint value) : ISerializable
{
	public static readonly UIntPtr Zero;

	private unsafe void* _pointer = null;

	public static int Size => 0;

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public static bool operator ==(UIntPtr value1, UIntPtr value2)
	{
		return false;
	}
}

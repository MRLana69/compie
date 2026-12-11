using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public sealed class Pointer : ISerializable
{
	private unsafe void* _ptr;

	private RuntimeType _ptrType;

	private Pointer()
	{
	}

	private Pointer(SerializationInfo info, StreamingContext context)
	{
	}

	public unsafe static object Box(void* ptr, Type type)
	{
		return null;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

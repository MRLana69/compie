using System.Runtime.Serialization;

namespace System.Reflection;

internal abstract class RuntimeEventInfo : EventInfo, ISerializable
{
	internal BindingFlags BindingFlags => BindingFlags.Default;

	public override Module Module => null;

	private RuntimeType ReflectedTypeInternal => null;

	internal RuntimeType GetDeclaringTypeInternal()
	{
		return null;
	}

	internal RuntimeModule GetRuntimeModule()
	{
		return null;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

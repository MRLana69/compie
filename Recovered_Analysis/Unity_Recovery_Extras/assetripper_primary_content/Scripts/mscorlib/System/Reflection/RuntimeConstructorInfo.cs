using System.Runtime.Serialization;

namespace System.Reflection;

internal abstract class RuntimeConstructorInfo : ConstructorInfo, ISerializable
{
	public override Module Module => null;

	internal BindingFlags BindingFlags => BindingFlags.Default;

	private RuntimeType ReflectedTypeInternal => null;

	internal RuntimeModule GetRuntimeModule()
	{
		return null;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal string SerializationToString()
	{
		return null;
	}

	internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context)
	{
	}
}

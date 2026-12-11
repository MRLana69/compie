using System.Runtime.Serialization;

namespace System.Reflection;

internal abstract class RuntimeMethodInfo : MethodInfo, ISerializable
{
	internal BindingFlags BindingFlags => BindingFlags.Default;

	public override Module Module => null;

	private RuntimeType ReflectedTypeInternal => null;

	internal override string FormatNameAndSig(bool serialization)
	{
		return null;
	}

	public override Delegate CreateDelegate(Type delegateType)
	{
		return null;
	}

	public override Delegate CreateDelegate(Type delegateType, object target)
	{
		return null;
	}

	public override string ToString()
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

	internal string SerializationToString()
	{
		return null;
	}
}

using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
internal class MonoModule : RuntimeModule
{
	public override Assembly Assembly => null;

	public override string ScopeName => null;

	public override Guid ModuleVersionId => default;

	public override bool IsResource()
	{
		return false;
	}

	public override object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public override bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal RuntimeAssembly GetRuntimeAssembly()
	{
		return null;
	}
}

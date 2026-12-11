using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
internal class MonoParameterInfo : RuntimeParameterInfo
{
	public override object DefaultValue => null;

	internal MonoParameterInfo(ParameterInfo pinfo, MemberInfo member)
	{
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
}

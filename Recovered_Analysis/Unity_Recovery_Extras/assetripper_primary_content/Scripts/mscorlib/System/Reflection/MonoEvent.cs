using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
internal sealed class MonoEvent : RuntimeEventInfo
{
	private IntPtr klass;

	private IntPtr handle;

	public override Type DeclaringType => null;

	public override Type ReflectedType => null;

	public override string Name => null;

	public override MethodInfo GetAddMethod(bool nonPublic)
	{
		return null;
	}

	public override MethodInfo GetRaiseMethod(bool nonPublic)
	{
		return null;
	}

	public override MethodInfo GetRemoveMethod(bool nonPublic)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool IsDefined(Type attributeType, bool inherit)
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

	public override IList<CustomAttributeData> GetCustomAttributesData()
	{
		return null;
	}
}

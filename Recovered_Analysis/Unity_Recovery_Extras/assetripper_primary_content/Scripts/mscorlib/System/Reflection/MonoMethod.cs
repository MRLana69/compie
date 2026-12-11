using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
internal class MonoMethod : RuntimeMethodInfo
{
	internal IntPtr mhandle;

	private string name;

	private Type reftype;

	public override Type ReturnType => null;

	public override RuntimeMethodHandle MethodHandle => default;

	public override MethodAttributes Attributes => MethodAttributes.PrivateScope;

	public override CallingConventions CallingConvention => (CallingConventions)0;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

	public override bool IsGenericMethodDefinition => false;

	public override bool IsGenericMethod => false;

	public override bool ContainsGenericParameters => false;

	public override bool IsSecurityCritical => false;

	internal MonoMethod()
	{
	}

	internal static string get_name(MethodBase method)
	{
		return null;
	}

	internal static MonoMethod get_base_method(MonoMethod method, bool definition)
	{
		return null;
	}

	public override MethodInfo GetBaseDefinition()
	{
		return null;
	}

	internal override MethodInfo GetBaseMethod()
	{
		return null;
	}

	public override MethodImplAttributes GetMethodImplementationFlags()
	{
		return MethodImplAttributes.IL;
	}

	public override ParameterInfo[] GetParameters()
	{
		return null;
	}

	internal override ParameterInfo[] GetParametersInternal()
	{
		return null;
	}

	internal override int GetParametersCount()
	{
		return 0;
	}

	internal object InternalInvoke(object obj, object[] parameters, out Exception exc)
	{
		exc = null;
		return null;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
	{
		return null;
	}

	internal static void ConvertValues(Binder binder, object[] args, ParameterInfo[] pinfo, CultureInfo culture, BindingFlags invokeAttr)
	{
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

	internal void GetPInvoke(out PInvokeAttributes flags, out string entryPoint, out string dllName)
	{
		flags = default;
		entryPoint = null;
		dllName = null;
	}

	internal object[] GetPseudoCustomAttributes()
	{
		return null;
	}

	public override MethodInfo MakeGenericMethod(params Type[] methodInstantiation)
	{
		return null;
	}

	private MethodInfo MakeGenericMethod_impl(Type[] types)
	{
		return null;
	}

	public override Type[] GetGenericArguments()
	{
		return null;
	}

	private MethodInfo GetGenericMethodDefinition_impl()
	{
		return null;
	}

	public override MethodInfo GetGenericMethodDefinition()
	{
		return null;
	}

	public override MethodBody GetMethodBody()
	{
		return null;
	}

	public override IList<CustomAttributeData> GetCustomAttributesData()
	{
		return null;
	}

	private static int get_core_clr_security_level()
	{
		return 0;
	}
}

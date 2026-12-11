using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class MethodBase : MemberInfo, _MethodBase
{
	public abstract RuntimeMethodHandle MethodHandle { get; }

	public abstract MethodAttributes Attributes { get; }

	public virtual CallingConventions CallingConvention => (CallingConventions)0;

	public virtual bool IsGenericMethodDefinition => false;

	public virtual bool ContainsGenericParameters => false;

	public virtual bool IsGenericMethod => false;

	public virtual bool IsSecurityCritical => false;

	public bool IsPublic => false;

	public bool IsStatic => false;

	public bool IsFinal => false;

	public bool IsVirtual => false;

	public bool IsAbstract => false;

	public bool IsSpecialName => false;

	public bool IsConstructor => false;

	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle)
	{
		return null;
	}

	public static bool operator ==(MethodBase left, MethodBase right)
	{
		return false;
	}

	public static bool operator !=(MethodBase left, MethodBase right)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal virtual ParameterInfo[] GetParametersNoCopy()
	{
		return null;
	}

	public abstract ParameterInfo[] GetParameters();

	public abstract MethodImplAttributes GetMethodImplementationFlags();

	public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	public virtual Type[] GetGenericArguments()
	{
		return null;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public object Invoke(object obj, object[] parameters)
	{
		return null;
	}

	public virtual MethodBody GetMethodBody()
	{
		return null;
	}

	internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization)
	{
		return null;
	}

	internal virtual string FormatNameAndSig(bool serialization)
	{
		return null;
	}

	internal virtual Type[] GetParameterTypes()
	{
		return null;
	}

	internal virtual ParameterInfo[] GetParametersInternal()
	{
		return null;
	}

	internal virtual int GetParametersCount()
	{
		return 0;
	}

	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle)
	{
		return null;
	}

	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType)
	{
		return null;
	}

	internal static MethodBody GetMethodBodyInternal(IntPtr handle)
	{
		return null;
	}

	internal static MethodBody GetMethodBody(IntPtr handle)
	{
		return null;
	}

	private static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle)
	{
		return null;
	}

	internal static MethodBase GetMethodFromHandleInternalType_native(IntPtr method_handle, IntPtr type_handle, bool genericCheck)
	{
		return null;
	}
}

using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Mono;

namespace System.Reflection;

[Serializable]
public abstract class PropertyInfo : MemberInfo, _PropertyInfo
{
	public abstract PropertyAttributes Attributes { get; }

	public abstract bool CanRead { get; }

	public abstract bool CanWrite { get; }

	public override MemberTypes MemberType => (MemberTypes)0;

	public abstract Type PropertyType { get; }

	public abstract MethodInfo[] GetAccessors(bool nonPublic);

	public MethodInfo GetGetMethod()
	{
		return null;
	}

	public abstract MethodInfo GetGetMethod(bool nonPublic);

	public abstract ParameterInfo[] GetIndexParameters();

	public MethodInfo GetSetMethod()
	{
		return null;
	}

	public abstract MethodInfo GetSetMethod(bool nonPublic);

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual object GetValue(object obj, object[] index)
	{
		return null;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public object GetValue(object obj)
	{
		return null;
	}

	public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	[DebuggerStepThrough]
	[DebuggerHidden]
	public virtual void SetValue(object obj, object value, object[] index)
	{
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public void SetValue(object obj, object value)
	{
	}

	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	public virtual Type[] GetOptionalCustomModifiers()
	{
		return null;
	}

	public virtual Type[] GetRequiredCustomModifiers()
	{
		return null;
	}

	private static NotImplementedException CreateNIE()
	{
		return null;
	}

	public virtual object GetConstantValue()
	{
		return null;
	}

	public virtual object GetRawConstantValue()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(PropertyInfo left, PropertyInfo right)
	{
		return false;
	}

	public static bool operator !=(PropertyInfo left, PropertyInfo right)
	{
		return false;
	}

	private static PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle)
	{
		return null;
	}

	internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType)
	{
		return null;
	}
}

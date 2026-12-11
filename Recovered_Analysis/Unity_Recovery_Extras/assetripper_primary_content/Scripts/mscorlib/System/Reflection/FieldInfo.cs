using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class FieldInfo : MemberInfo, _FieldInfo
{
	public abstract FieldAttributes Attributes { get; }

	public abstract RuntimeFieldHandle FieldHandle { get; }

	public abstract Type FieldType { get; }

	public override MemberTypes MemberType => (MemberTypes)0;

	public bool IsLiteral => false;

	public bool IsStatic => false;

	public bool IsInitOnly => false;

	public bool IsPublic => false;

	public bool IsPrivate => false;

	public bool IsNotSerialized => false;

	public abstract object GetValue(object obj);

	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

	[DebuggerHidden]
	[DebuggerStepThrough]
	public void SetValue(object obj, object value)
	{
	}

	private static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle)
	{
		return null;
	}

	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle)
	{
		return null;
	}

	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType)
	{
		return null;
	}

	internal virtual int GetFieldOffset()
	{
		return 0;
	}

	public virtual void SetValueDirect(TypedReference obj, object value)
	{
	}

	private MarshalAsAttribute get_marshal_info()
	{
		return null;
	}

	internal object[] GetPseudoCustomAttributes()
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

	public static bool operator ==(FieldInfo left, FieldInfo right)
	{
		return false;
	}

	public static bool operator !=(FieldInfo left, FieldInfo right)
	{
		return false;
	}
}

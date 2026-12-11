using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
internal class MonoField : RtFieldInfo
{
	internal IntPtr klass;

	internal RuntimeFieldHandle fhandle;

	private string name;

	private Type type;

	private FieldAttributes attrs;

	public override FieldAttributes Attributes => FieldAttributes.PrivateScope;

	public override RuntimeFieldHandle FieldHandle => default;

	public override Type FieldType => null;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

	private Type ResolveType()
	{
		return null;
	}

	private Type GetParentType(bool declaring)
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

	internal override int GetFieldOffset()
	{
		return 0;
	}

	private object GetValueInternal(object obj)
	{
		return null;
	}

	public override object GetValue(object obj)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	private static void SetValueInternal(FieldInfo fi, object obj, object value)
	{
	}

	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
	{
	}

	public override object GetRawConstantValue()
	{
		return null;
	}

	public override IList<CustomAttributeData> GetCustomAttributesData()
	{
		return null;
	}

	private void CheckGeneric()
	{
	}
}

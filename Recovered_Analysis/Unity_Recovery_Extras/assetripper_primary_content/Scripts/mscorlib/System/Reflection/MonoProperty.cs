using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
internal class MonoProperty : RuntimePropertyInfo
{
	private delegate object GetterAdapter(object _this);

	private delegate R Getter<T, R>(T _this);

	private delegate R StaticGetter<R>();

	internal IntPtr klass;

	internal IntPtr prop;

	private MonoPropertyInfo info;

	private PInfo cached;

	private GetterAdapter cached_getter;

	public override PropertyAttributes Attributes => PropertyAttributes.None;

	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override Type PropertyType => null;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

	private void CachePropertyInfo(PInfo flags)
	{
	}

	public override MethodInfo[] GetAccessors(bool nonPublic)
	{
		return null;
	}

	public override MethodInfo GetGetMethod(bool nonPublic)
	{
		return null;
	}

	public override ParameterInfo[] GetIndexParameters()
	{
		return null;
	}

	public override MethodInfo GetSetMethod(bool nonPublic)
	{
		return null;
	}

	public override object GetConstantValue()
	{
		return null;
	}

	public override object GetRawConstantValue()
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

	private static object GetterAdapterFrame<T, R>(Getter<T, R> getter, object obj)
	{
		return null;
	}

	private static object StaticGetterAdapterFrame<R>(StaticGetter<R> getter, object obj)
	{
		return null;
	}

	private static GetterAdapter CreateGetterDelegate(MethodInfo method)
	{
		return null;
	}

	public override object GetValue(object obj, object[] index)
	{
		return null;
	}

	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
	{
		return null;
	}

	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
	{
	}

	public override Type[] GetOptionalCustomModifiers()
	{
		return null;
	}

	public override Type[] GetRequiredCustomModifiers()
	{
		return null;
	}

	public override IList<CustomAttributeData> GetCustomAttributesData()
	{
		return null;
	}
}

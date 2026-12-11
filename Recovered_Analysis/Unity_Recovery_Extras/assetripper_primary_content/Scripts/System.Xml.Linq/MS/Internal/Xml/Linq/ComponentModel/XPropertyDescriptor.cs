using System;
using System.ComponentModel;
using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal abstract class XPropertyDescriptor<T, TProperty> : PropertyDescriptor where T : XObject
{
	public override Type ComponentType => null;

	public override bool IsReadOnly => false;

	public override Type PropertyType => null;

	public XPropertyDescriptor(string name)
		: base((string)null, (Attribute[])null)
	{
	}

	public override void SetValue(object component, object value)
	{
	}

	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}
}

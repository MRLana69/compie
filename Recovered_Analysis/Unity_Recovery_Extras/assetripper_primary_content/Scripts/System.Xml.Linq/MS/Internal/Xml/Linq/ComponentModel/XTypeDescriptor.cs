using System;
using System.ComponentModel;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XTypeDescriptor<T> : CustomTypeDescriptor
{
	public XTypeDescriptor(ICustomTypeDescriptor parent)
	{
	}

	public override PropertyDescriptorCollection GetProperties()
	{
		return null;
	}

	public override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		return null;
	}
}

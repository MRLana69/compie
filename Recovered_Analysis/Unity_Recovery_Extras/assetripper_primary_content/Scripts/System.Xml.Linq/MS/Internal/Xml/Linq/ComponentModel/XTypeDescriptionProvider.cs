using System;
using System.ComponentModel;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XTypeDescriptionProvider<T> : TypeDescriptionProvider
{
	public override ICustomTypeDescriptor GetTypeDescriptor(Type type, object instance)
	{
		return null;
	}
}

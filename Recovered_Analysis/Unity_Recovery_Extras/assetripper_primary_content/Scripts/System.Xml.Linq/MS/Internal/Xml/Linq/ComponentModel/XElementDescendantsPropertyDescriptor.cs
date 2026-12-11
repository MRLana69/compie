using System.Collections.Generic;
using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XElementDescendantsPropertyDescriptor : XPropertyDescriptor<XElement, IEnumerable<XElement>>
{
	private XDeferredAxis<XElement> value;

	public XElementDescendantsPropertyDescriptor()
		: base((string)null)
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}
}

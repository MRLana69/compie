using System.Collections.Generic;
using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XElementElementsPropertyDescriptor : XPropertyDescriptor<XElement, IEnumerable<XElement>>
{
	private XDeferredAxis<XElement> value;

	public XElementElementsPropertyDescriptor()
		: base((string)null)
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}
}

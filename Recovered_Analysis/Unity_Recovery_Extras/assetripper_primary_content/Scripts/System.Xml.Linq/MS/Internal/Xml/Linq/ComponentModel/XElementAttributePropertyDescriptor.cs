using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XElementAttributePropertyDescriptor : XPropertyDescriptor<XElement, object>
{
	private XDeferredSingleton<XAttribute> value;

	public XElementAttributePropertyDescriptor()
		: base((string)null)
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}
}

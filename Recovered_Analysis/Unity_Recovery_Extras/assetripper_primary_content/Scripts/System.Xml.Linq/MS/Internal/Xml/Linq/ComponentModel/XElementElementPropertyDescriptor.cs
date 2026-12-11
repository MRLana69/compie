using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XElementElementPropertyDescriptor : XPropertyDescriptor<XElement, object>
{
	private XDeferredSingleton<XElement> value;

	public XElementElementPropertyDescriptor()
		: base((string)null)
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}
}

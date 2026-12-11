using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XElementXmlPropertyDescriptor : XPropertyDescriptor<XElement, string>
{
	private XElement element;

	public XElementXmlPropertyDescriptor()
		: base((string)null)
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}
}

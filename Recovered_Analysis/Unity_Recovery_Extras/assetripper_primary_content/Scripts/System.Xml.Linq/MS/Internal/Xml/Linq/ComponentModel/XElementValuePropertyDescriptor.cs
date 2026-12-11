using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XElementValuePropertyDescriptor : XPropertyDescriptor<XElement, string>
{
	private XElement element;

	public override bool IsReadOnly => false;

	public XElementValuePropertyDescriptor()
		: base((string)null)
	{
	}

	public override object GetValue(object component)
	{
		return null;
	}

	public override void SetValue(object component, object value)
	{
	}
}

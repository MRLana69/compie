using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XAttributeValuePropertyDescriptor : XPropertyDescriptor<XAttribute, string>
{
	private XAttribute attribute;

	public override bool IsReadOnly => false;

	public XAttributeValuePropertyDescriptor()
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

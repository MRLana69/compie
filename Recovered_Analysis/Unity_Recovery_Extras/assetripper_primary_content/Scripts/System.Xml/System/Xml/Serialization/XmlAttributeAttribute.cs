using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization;

public class XmlAttributeAttribute : Attribute
{
	private string attributeName;

	private string dataType;

	private Type type;

	private XmlSchemaForm form;

	private string ns;

	public string AttributeName => null;

	public string DataType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaForm Form => XmlSchemaForm.None;

	public string Namespace => null;

	public XmlAttributeAttribute(string attributeName)
	{
	}

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

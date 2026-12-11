using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization;

public class XmlArrayAttribute : Attribute
{
	private string elementName;

	private XmlSchemaForm form;

	private bool isNullable;

	private string ns;

	private int order;

	public string ElementName => null;

	public XmlSchemaForm Form => XmlSchemaForm.None;

	public bool IsNullable => false;

	public string Namespace => null;

	public int Order => 0;

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

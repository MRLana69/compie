using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization;

public class XmlArrayItemAttribute : Attribute
{
	private string dataType;

	private string elementName;

	private XmlSchemaForm form;

	private string ns;

	private bool isNullable;

	private bool isNullableSpecified;

	private int nestingLevel;

	private Type type;

	public string DataType => null;

	public string ElementName => null;

	public XmlSchemaForm Form => XmlSchemaForm.None;

	public string Namespace => null;

	public bool IsNullable => false;

	internal bool IsNullableSpecified => false;

	public Type Type => null;

	public int NestingLevel => 0;

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

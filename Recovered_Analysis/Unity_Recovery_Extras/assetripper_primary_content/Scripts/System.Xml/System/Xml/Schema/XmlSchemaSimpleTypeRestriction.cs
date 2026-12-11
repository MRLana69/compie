namespace System.Xml.Schema;

public class XmlSchemaSimpleTypeRestriction : XmlSchemaSimpleTypeContent
{
	private XmlQualifiedName baseTypeName;

	private XmlSchemaSimpleType baseType;

	private XmlSchemaObjectCollection facets;

	public XmlQualifiedName BaseTypeName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaSimpleType BaseType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaObjectCollection Facets => null;

	internal override XmlSchemaObject Clone()
	{
		return null;
	}
}

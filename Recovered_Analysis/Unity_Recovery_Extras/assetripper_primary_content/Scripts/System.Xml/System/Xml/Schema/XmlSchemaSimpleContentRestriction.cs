namespace System.Xml.Schema;

public class XmlSchemaSimpleContentRestriction : XmlSchemaContent
{
	private XmlQualifiedName baseTypeName;

	private XmlSchemaSimpleType baseType;

	private XmlSchemaObjectCollection facets;

	private XmlSchemaObjectCollection attributes;

	private XmlSchemaAnyAttribute anyAttribute;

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

	public XmlSchemaObjectCollection Attributes => null;

	public XmlSchemaAnyAttribute AnyAttribute
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
	{
	}
}

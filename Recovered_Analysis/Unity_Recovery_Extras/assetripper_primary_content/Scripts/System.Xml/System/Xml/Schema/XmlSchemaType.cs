using System.Xml.Serialization;

namespace System.Xml.Schema;

public class XmlSchemaType : XmlSchemaAnnotated
{
	private string name;

	private XmlSchemaDerivationMethod final;

	private XmlSchemaDerivationMethod derivedBy;

	private XmlSchemaType baseSchemaType;

	private XmlSchemaDatatype datatype;

	private XmlSchemaDerivationMethod finalResolved;

	private SchemaElementDecl elementDecl;

	private XmlQualifiedName qname;

	private XmlSchemaType redefined;

	private XmlSchemaContentType contentType;

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaDerivationMethod Final
	{
		get
		{
			return XmlSchemaDerivationMethod.Empty;
		}
		set
		{
		}
	}

	[XmlIgnore]
	public XmlQualifiedName QualifiedName => null;

	[XmlIgnore]
	public XmlSchemaDerivationMethod FinalResolved => XmlSchemaDerivationMethod.Empty;

	[XmlIgnore]
	public XmlSchemaType BaseXmlSchemaType => null;

	[XmlIgnore]
	public XmlSchemaDerivationMethod DerivedBy => XmlSchemaDerivationMethod.Empty;

	[XmlIgnore]
	public XmlSchemaDatatype Datatype => null;

	[XmlIgnore]
	public virtual bool IsMixed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[XmlIgnore]
	public XmlTypeCode TypeCode => XmlTypeCode.None;

	[XmlIgnore]
	internal XmlValueConverter ValueConverter => null;

	internal XmlSchemaContentType SchemaContentType => XmlSchemaContentType.TextOnly;

	internal SchemaElementDecl ElementDecl
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[XmlIgnore]
	internal XmlSchemaType Redefined
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[XmlIgnore]
	internal override string NameAttribute
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlQualifiedName qualifiedName)
	{
		return null;
	}

	public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode)
	{
		return null;
	}

	public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName)
	{
		return null;
	}

	internal void SetQualifiedName(XmlQualifiedName value)
	{
	}

	internal void SetFinalResolved(XmlSchemaDerivationMethod value)
	{
	}

	internal void SetBaseSchemaType(XmlSchemaType value)
	{
	}

	internal void SetDerivedBy(XmlSchemaDerivationMethod value)
	{
	}

	internal void SetDatatype(XmlSchemaDatatype value)
	{
	}

	internal void SetContentType(XmlSchemaContentType value)
	{
	}

	public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except)
	{
		return false;
	}

	internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except)
	{
		return false;
	}
}

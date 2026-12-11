using System.Xml.Serialization;

namespace System.Xml.Schema;

public class XmlSchemaElement : XmlSchemaParticle
{
	private bool isAbstract;

	private bool hasAbstractAttribute;

	private bool isNillable;

	private bool hasNillableAttribute;

	private bool isLocalTypeDerivationChecked;

	private XmlSchemaDerivationMethod block;

	private XmlSchemaDerivationMethod final;

	private XmlSchemaForm form;

	private string defaultValue;

	private string fixedValue;

	private string name;

	private XmlQualifiedName refName;

	private XmlQualifiedName substitutionGroup;

	private XmlQualifiedName typeName;

	private XmlSchemaType type;

	private XmlQualifiedName qualifiedName;

	private XmlSchemaType elementType;

	private XmlSchemaDerivationMethod blockResolved;

	private XmlSchemaDerivationMethod finalResolved;

	private XmlSchemaObjectCollection constraints;

	private SchemaElementDecl elementDecl;

	public bool IsAbstract
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public XmlSchemaDerivationMethod Block
	{
		get
		{
			return XmlSchemaDerivationMethod.Empty;
		}
		set
		{
		}
	}

	public string DefaultValue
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

	public string FixedValue
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaForm Form
	{
		get
		{
			return XmlSchemaForm.None;
		}
		set
		{
		}
	}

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

	public bool IsNillable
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
	internal bool HasNillableAttribute => false;

	[XmlIgnore]
	internal bool HasAbstractAttribute => false;

	public XmlQualifiedName RefName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlQualifiedName SubstitutionGroup
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlQualifiedName SchemaTypeName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaType SchemaType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaObjectCollection Constraints => null;

	[XmlIgnore]
	public XmlQualifiedName QualifiedName => null;

	[XmlIgnore]
	public XmlSchemaType ElementSchemaType => null;

	[XmlIgnore]
	public XmlSchemaDerivationMethod BlockResolved => XmlSchemaDerivationMethod.Empty;

	[XmlIgnore]
	public XmlSchemaDerivationMethod FinalResolved => XmlSchemaDerivationMethod.Empty;

	internal bool HasConstraints => false;

	internal bool IsLocalTypeDerivationChecked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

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

	[XmlIgnore]
	internal override string NameString => null;

	internal void SetQualifiedName(XmlQualifiedName value)
	{
	}

	internal void SetElementType(XmlSchemaType value)
	{
	}

	internal void SetBlockResolved(XmlSchemaDerivationMethod value)
	{
	}

	internal void SetFinalResolved(XmlSchemaDerivationMethod value)
	{
	}

	internal override XmlSchemaObject Clone()
	{
		return null;
	}

	internal XmlSchemaObject Clone(XmlSchema parentSchema)
	{
		return null;
	}
}

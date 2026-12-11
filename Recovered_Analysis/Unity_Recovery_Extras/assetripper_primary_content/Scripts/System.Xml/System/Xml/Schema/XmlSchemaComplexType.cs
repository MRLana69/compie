using System.Xml.Serialization;

namespace System.Xml.Schema;

public class XmlSchemaComplexType : XmlSchemaType
{
	private XmlSchemaDerivationMethod block;

	private XmlSchemaContentModel contentModel;

	private XmlSchemaParticle particle;

	private XmlSchemaObjectCollection attributes;

	private XmlSchemaAnyAttribute anyAttribute;

	private XmlSchemaParticle contentTypeParticle;

	private XmlSchemaDerivationMethod blockResolved;

	private XmlSchemaObjectTable localElements;

	private XmlSchemaObjectTable attributeUses;

	private XmlSchemaAnyAttribute attributeWildcard;

	private static XmlSchemaComplexType anyTypeLax;

	private static XmlSchemaComplexType anyTypeSkip;

	private static XmlSchemaComplexType untypedAnyType;

	private byte pvFlags;

	[XmlIgnore]
	internal static XmlSchemaComplexType AnyType => null;

	[XmlIgnore]
	internal static XmlSchemaComplexType UntypedAnyType => null;

	internal static ContentValidator AnyTypeContentValidator => null;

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

	public override bool IsMixed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public XmlSchemaContentModel ContentModel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public XmlSchemaParticle Particle
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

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

	[XmlIgnore]
	public XmlSchemaContentType ContentType => XmlSchemaContentType.TextOnly;

	[XmlIgnore]
	public XmlSchemaParticle ContentTypeParticle => null;

	[XmlIgnore]
	public XmlSchemaDerivationMethod BlockResolved => XmlSchemaDerivationMethod.Empty;

	[XmlIgnore]
	public XmlSchemaObjectTable AttributeUses => null;

	[XmlIgnore]
	public XmlSchemaAnyAttribute AttributeWildcard => null;

	[XmlIgnore]
	internal XmlSchemaObjectTable LocalElements => null;

	internal bool HasWildCard
	{
		set
		{
		}
	}

	static XmlSchemaComplexType()
	{
	}

	private static XmlSchemaComplexType CreateAnyType(XmlSchemaContentProcessing processContents)
	{
		return null;
	}

	internal void SetContentTypeParticle(XmlSchemaParticle value)
	{
	}

	internal void SetBlockResolved(XmlSchemaDerivationMethod value)
	{
	}

	internal void SetAttributeWildcard(XmlSchemaAnyAttribute value)
	{
	}

	internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
	{
	}

	internal bool ContainsIdAttribute(bool findAll)
	{
		return false;
	}

	internal override XmlSchemaObject Clone()
	{
		return null;
	}

	internal XmlSchemaObject Clone(XmlSchema parentSchema)
	{
		return null;
	}

	private void ClearCompiledState()
	{
	}

	internal static XmlSchemaObjectCollection CloneAttributes(XmlSchemaObjectCollection attributes)
	{
		return null;
	}

	private static XmlSchemaObjectCollection CloneGroupBaseParticles(XmlSchemaObjectCollection groupBaseParticles, XmlSchema parentSchema)
	{
		return null;
	}

	internal static XmlSchemaParticle CloneParticle(XmlSchemaParticle particle, XmlSchema parentSchema)
	{
		return null;
	}

	private static XmlSchemaForm GetResolvedElementForm(XmlSchema parentSchema, XmlSchemaElement element)
	{
		return XmlSchemaForm.None;
	}

	internal static bool HasParticleRef(XmlSchemaParticle particle, XmlSchema parentSchema)
	{
		return false;
	}

	internal static bool HasAttributeQNameRef(XmlSchemaObjectCollection attributes)
	{
		return false;
	}
}

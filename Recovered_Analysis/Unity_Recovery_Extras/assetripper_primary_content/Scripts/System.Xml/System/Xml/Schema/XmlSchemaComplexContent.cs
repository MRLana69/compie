using System.Xml.Serialization;

namespace System.Xml.Schema;

public class XmlSchemaComplexContent : XmlSchemaContentModel
{
	private XmlSchemaContent content;

	private bool isMixed;

	private bool hasMixedAttribute;

	public bool IsMixed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override XmlSchemaContent Content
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
	internal bool HasMixedAttribute => false;
}

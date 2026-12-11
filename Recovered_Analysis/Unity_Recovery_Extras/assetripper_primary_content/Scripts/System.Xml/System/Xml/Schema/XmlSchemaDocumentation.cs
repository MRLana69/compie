using System.Xml.Serialization;

namespace System.Xml.Schema;

public class XmlSchemaDocumentation : XmlSchemaObject
{
	private string source;

	private string language;

	private XmlNode[] markup;

	private static XmlSchemaSimpleType languageType;

	public string Source
	{
		set
		{
		}
	}

	public string Language
	{
		set
		{
		}
	}

	[XmlText]
	[XmlAnyElement]
	public XmlNode[] Markup
	{
		set
		{
		}
	}
}

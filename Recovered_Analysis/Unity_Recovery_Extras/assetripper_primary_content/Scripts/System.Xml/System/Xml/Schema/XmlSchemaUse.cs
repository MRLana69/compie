using System.Xml.Serialization;

namespace System.Xml.Schema;

public enum XmlSchemaUse
{
	[XmlIgnore]
	None = 0,
	Optional = 1,
	Prohibited = 2,
	Required = 3
}

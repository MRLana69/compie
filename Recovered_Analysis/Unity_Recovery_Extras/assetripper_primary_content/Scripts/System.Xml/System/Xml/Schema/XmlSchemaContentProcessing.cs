using System.Xml.Serialization;

namespace System.Xml.Schema;

public enum XmlSchemaContentProcessing
{
	[XmlIgnore]
	None = 0,
	Skip = 1,
	Lax = 2,
	Strict = 3
}

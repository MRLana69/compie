using System.Xml.Serialization;

namespace System.Xml.Schema;

public enum XmlSchemaForm
{
	[XmlIgnore]
	None = 0,
	Qualified = 1,
	Unqualified = 2
}

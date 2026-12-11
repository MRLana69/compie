using System.Xml.Serialization;

namespace System.Xml.Schema;

[Flags]
public enum XmlSchemaDerivationMethod
{
	Empty = 0,
	Substitution = 1,
	Extension = 2,
	Restriction = 4,
	List = 8,
	Union = 0x10,
	All = 0xFF,
	[XmlIgnore]
	None = 0x100
}

using System.Collections;
using System.Text;

namespace System.Xml.Serialization;

public class XmlAttributeOverrides
{
	private Hashtable overrides;

	// C# has no syntax for parameterized property 'Item'.
	public XmlAttributes get_Item(Type type)
	{
		return null;
	}

	// C# has no syntax for parameterized property 'Item'.
	public XmlAttributes get_Item(Type type, string member)
	{
		return null;
	}

	private TypeMember GetKey(Type type, string member)
	{
		return null;
	}

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

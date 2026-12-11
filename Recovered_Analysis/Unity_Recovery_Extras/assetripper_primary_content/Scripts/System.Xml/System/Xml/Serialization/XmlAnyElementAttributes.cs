using System.Collections;
using System.Text;

namespace System.Xml.Serialization;

public class XmlAnyElementAttributes : CollectionBase
{
	// C# has no syntax for parameterized property 'Item'.
	public XmlAnyElementAttribute get_Item(int index)
	{
		return null;
	}

	internal int Order => 0;

	public int Add(XmlAnyElementAttribute attribute)
	{
		return 0;
	}

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

using System.Collections;
using System.Text;

namespace System.Xml.Serialization;

public class XmlElementAttributes : CollectionBase
{
	// C# has no syntax for parameterized property 'Item'.
	public XmlElementAttribute get_Item(int index)
	{
		return null;
	}

	internal int Order => 0;

	public int Add(XmlElementAttribute attribute)
	{
		return 0;
	}

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

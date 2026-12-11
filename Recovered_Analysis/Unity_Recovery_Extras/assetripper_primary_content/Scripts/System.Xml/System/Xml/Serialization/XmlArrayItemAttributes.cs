using System.Collections;
using System.Text;

namespace System.Xml.Serialization;

public class XmlArrayItemAttributes : CollectionBase
{
	// C# has no syntax for parameterized property 'Item'.
	public XmlArrayItemAttribute get_Item(int index)
	{
		return null;
	}

	public int Add(XmlArrayItemAttribute attribute)
	{
		return 0;
	}

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

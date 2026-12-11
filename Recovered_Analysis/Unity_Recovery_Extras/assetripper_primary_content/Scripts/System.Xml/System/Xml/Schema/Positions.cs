using System.Collections;

namespace System.Xml.Schema;

internal class Positions
{
	private ArrayList positions;

	// C# has no syntax for parameterized property 'Item'.
	public Position get_Item(int pos)
	{
		return default;
	}

	public int Count => 0;

	public int Add(int symbol, object particle)
	{
		return 0;
	}
}

using System.Collections;

namespace System.ComponentModel;

public class ComponentCollection : ReadOnlyCollectionBase
{
	// C# has no syntax for parameterized property 'Item'.
	public virtual IComponent get_Item(string name)
	{
		return null;
	}
}

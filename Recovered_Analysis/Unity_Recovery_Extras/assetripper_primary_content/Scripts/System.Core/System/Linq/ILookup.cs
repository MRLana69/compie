using System.Collections;
using System.Collections.Generic;

namespace System.Linq;

public interface ILookup<TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
{
	// C# has no syntax for parameterized property 'Item'.
	IEnumerable<TElement> get_Item(TKey key);
}

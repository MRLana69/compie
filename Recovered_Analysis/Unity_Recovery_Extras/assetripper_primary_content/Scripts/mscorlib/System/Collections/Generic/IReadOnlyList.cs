namespace System.Collections.Generic;

public interface IReadOnlyList<out T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	// C# has no syntax for parameterized property 'Item'.
	T get_Item(int index);
}

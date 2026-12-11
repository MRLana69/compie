namespace System.Collections.Generic;

public interface IList<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	// C# has no syntax for parameterized property 'Item'.
	T get_Item(int index);

	void set_Item(int index, T value);

	int IndexOf(T item);

	void Insert(int index, T item);

	void RemoveAt(int index);
}

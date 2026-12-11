namespace System.Collections;

public interface IList : ICollection, IEnumerable
{
	// C# has no syntax for parameterized property 'Item'.
	object get_Item(int index);

	void set_Item(int index, object value);

	bool IsReadOnly { get; }

	bool IsFixedSize { get; }

	int Add(object value);

	bool Contains(object value);

	void Clear();

	int IndexOf(object value);

	void Insert(int index, object value);

	void Remove(object value);

	void RemoveAt(int index);
}

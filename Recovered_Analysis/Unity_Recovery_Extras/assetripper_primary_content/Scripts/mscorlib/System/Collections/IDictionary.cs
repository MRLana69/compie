namespace System.Collections;

public interface IDictionary : ICollection, IEnumerable
{
	// C# has no syntax for parameterized property 'Item'.
	object get_Item(object key);

	void set_Item(object key, object value);

	ICollection Keys { get; }

	bool Contains(object key);

	void Add(object key, object value);

	new IDictionaryEnumerator GetEnumerator();

	void Remove(object key);
}

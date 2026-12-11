namespace System.Collections.Generic;

public interface IDictionary<TKey, TValue> : ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	// C# has no syntax for parameterized property 'Item'.
	TValue get_Item(TKey key);

	void set_Item(TKey key, TValue value);

	ICollection<TKey> Keys { get; }

	ICollection<TValue> Values { get; }

	bool ContainsKey(TKey key);

	void Add(TKey key, TValue value);

	bool Remove(TKey key);

	bool TryGetValue(TKey key, out TValue value);
}

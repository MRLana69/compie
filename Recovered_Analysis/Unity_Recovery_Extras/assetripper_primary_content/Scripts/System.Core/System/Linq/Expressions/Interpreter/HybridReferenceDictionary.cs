using System.Collections.Generic;

namespace System.Linq.Expressions.Interpreter;

internal class HybridReferenceDictionary<TKey, TValue> where TKey : class
{
	private KeyValuePair<TKey, TValue>[] _keysAndValues;

	private Dictionary<TKey, TValue> _dict;

	// C# has no syntax for parameterized property 'Item'.
	public TValue get_Item(TKey key)
	{
		return default;
	}

	public void set_Item(TKey key, TValue value)
	{
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	public void Remove(TKey key)
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return null;
	}

	private IEnumerator<KeyValuePair<TKey, TValue>> GetEnumeratorWorker()
	{
		return null;
	}
}

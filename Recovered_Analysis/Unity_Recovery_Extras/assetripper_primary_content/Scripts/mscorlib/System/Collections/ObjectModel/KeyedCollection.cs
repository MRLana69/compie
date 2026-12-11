using System.Collections.Generic;

namespace System.Collections.ObjectModel;

[Serializable]
public abstract class KeyedCollection<TKey, TItem> : Collection<TItem>
{
	private IEqualityComparer<TKey> comparer;

	private Dictionary<TKey, TItem> dict;

	private int keyCount;

	private int threshold;

	// C# has no syntax for parameterized property 'Item'.
	public TItem get_Item(TKey key)
	{
		return default;
	}

	protected IDictionary<TKey, TItem> Dictionary => null;

	protected KeyedCollection()
	{
	}

	protected KeyedCollection(IEqualityComparer<TKey> comparer)
	{
	}

	protected KeyedCollection(IEqualityComparer<TKey> comparer, int dictionaryCreationThreshold)
	{
	}

	public bool Contains(TKey key)
	{
		return false;
	}

	protected override void ClearItems()
	{
	}

	protected abstract TKey GetKeyForItem(TItem item);

	protected override void InsertItem(int index, TItem item)
	{
	}

	protected override void RemoveItem(int index)
	{
	}

	protected override void SetItem(int index, TItem item)
	{
	}

	private void AddKey(TKey key, TItem item)
	{
	}

	private void CreateDictionary()
	{
	}

	private void RemoveKey(TKey key)
	{
	}
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace System.Collections.Concurrent;

[Serializable]
public class ConcurrentDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	private sealed class Tables
	{
		internal readonly Node[] _buckets;

		internal readonly object[] _locks;

		internal int[] _countPerLock;

		internal Tables(Node[] buckets, object[] locks, int[] countPerLock)
		{
		}
	}

	[Serializable]
	private sealed class Node
	{
		internal readonly TKey _key;

		internal TValue _value;

		internal Node _next;

		internal readonly int _hashcode;

		internal Node(TKey key, TValue value, int hashcode, Node next)
		{
		}
	}

	[Serializable]
	private sealed class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private IEnumerator<KeyValuePair<TKey, TValue>> _enumerator;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public object Current => null;

		internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> dictionary)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private Tables _tables;

	private IEqualityComparer<TKey> _comparer;

	private readonly bool _growLockArray;

	private int _budget;

	private static readonly bool s_isValueWriteAtomic;

	// C# has no syntax for parameterized property 'Item'.
	public TValue get_Item(TKey key)
	{
		return default;
	}

	public void set_Item(TKey key, TValue value)
	{
	}

	public int Count => 0;

	public ICollection<TKey> Keys => null;

	public ICollection<TValue> Values => null;

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	ICollection IDictionary.Keys => null;

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object key)
	{
		return null;
	}

	void IDictionary.set_Item(object key, object value)
	{
	}

	object ICollection.SyncRoot => null;

	private static int DefaultConcurrencyLevel => 0;

	private static bool IsValueWriteAtomic()
	{
		return false;
	}

	public ConcurrentDictionary()
	{
	}

	internal ConcurrentDictionary(int concurrencyLevel, int capacity, bool growLockArray, IEqualityComparer<TKey> comparer)
	{
	}

	public bool TryAdd(TKey key, TValue value)
	{
		return false;
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool TryRemove(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue)
	{
		value = default;
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	private bool TryGetValueInternal(TKey key, int hashcode, out TValue value)
	{
		value = default;
		return false;
	}

	public void Clear()
	{
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	private void CopyToEntries(DictionaryEntry[] array, int index)
	{
	}

	private void CopyToObjects(object[] array, int index)
	{
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return null;
	}

	private bool TryAddInternal(TKey key, int hashcode, TValue value, bool updateIfExists, bool acquireLock, out TValue resultingValue)
	{
		resultingValue = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ThrowKeyNotFoundException()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ThrowKeyNullException()
	{
	}

	private int GetCountInternal()
	{
		return 0;
	}

	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory)
	{
		return default;
	}

	void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
	{
	}

	bool IDictionary<TKey, TValue>.Remove(TKey key)
	{
		return false;
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
	{
		return false;
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
	{
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void IDictionary.Add(object key, object value)
	{
	}

	bool IDictionary.Contains(object key)
	{
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return null;
	}

	void IDictionary.Remove(object key)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	private void GrowTable(Tables tables)
	{
	}

	private static int GetBucket(int hashcode, int bucketCount)
	{
		return 0;
	}

	private static void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount, int lockCount)
	{
		bucketNo = default;
		lockNo = default;
	}

	private void AcquireAllLocks(ref int locksAcquired)
	{
	}

	private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired)
	{
	}

	private void ReleaseLocks(int fromInclusive, int toExclusive)
	{
	}

	private ReadOnlyCollection<TKey> GetKeys()
	{
		return null;
	}

	private ReadOnlyCollection<TValue> GetValues()
	{
		return null;
	}
}

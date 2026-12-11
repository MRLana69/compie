using System.Runtime.Serialization;

namespace System.Collections.Generic;

[Serializable]
public class HashSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
	internal struct ElementCount
	{
		internal int uniqueCount;

		internal int unfoundCount;
	}

	internal struct Slot
	{
		internal int hashCode;

		internal int next;

		internal T value;
	}

	[Serializable]
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private HashSet<T> _set = null;

		private int _index = 0;

		private int _version = 0;

		private T _current = default;

		public T Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(HashSet<T> set)
		{
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}
	}

	private const int Lower31BitMask = int.MaxValue;

	private const int StackAllocThreshold = 100;

	private const int ShrinkThreshold = 3;

	private const string CapacityName = "Capacity";

	private const string ElementsName = "Elements";

	private const string ComparerName = "Comparer";

	private const string VersionName = "Version";

	private int[] _buckets;

	private Slot[] _slots;

	private int _count;

	private int _lastIndex;

	private int _freeList;

	private IEqualityComparer<T> _comparer;

	private int _version;

	private SerializationInfo _siInfo;

	public int Count => 0;

	bool ICollection<T>.IsReadOnly => false;

	public IEqualityComparer<T> Comparer => null;

	public HashSet()
	{
	}

	public HashSet(IEqualityComparer<T> comparer)
	{
	}

	public HashSet(IEnumerable<T> collection)
	{
	}

	public HashSet(IEnumerable<T> collection, IEqualityComparer<T> comparer)
	{
	}

	protected HashSet(SerializationInfo info, StreamingContext context)
	{
	}

	private void CopyFrom(HashSet<T> source)
	{
	}

	void ICollection<T>.Add(T item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void OnDeserialization(object sender)
	{
	}

	public bool Add(T item)
	{
		return false;
	}

	public void UnionWith(IEnumerable<T> other)
	{
	}

	public void IntersectWith(IEnumerable<T> other)
	{
	}

	public bool SetEquals(IEnumerable<T> other)
	{
		return false;
	}

	public void CopyTo(T[] array)
	{
	}

	public void CopyTo(T[] array, int arrayIndex, int count)
	{
	}

	public void TrimExcess()
	{
	}

	private void Initialize(int capacity)
	{
	}

	private void IncreaseCapacity()
	{
	}

	private void SetCapacity(int newSize)
	{
	}

	private bool AddIfNotPresent(T value)
	{
		return false;
	}

	private void AddValue(int index, int hashCode, T value)
	{
	}

	private bool ContainsAllElements(IEnumerable<T> other)
	{
		return false;
	}

	private void IntersectWithHashSetWithSameEC(HashSet<T> other)
	{
	}

	private void IntersectWithEnumerable(IEnumerable<T> other)
	{
	}

	private int InternalIndexOf(T item)
	{
		return 0;
	}

	private ElementCount CheckUniqueAndUnfoundElements(IEnumerable<T> other, bool returnIfUnfound)
	{
		return default;
	}

	private static bool AreEqualityComparersEqual(HashSet<T> set1, HashSet<T> set2)
	{
		return false;
	}

	private int InternalGetHashCode(T item)
	{
		return 0;
	}
}

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic;

[Serializable]
public class List<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[Serializable]
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private List<T> list = null;

		private int index = 0;

		private int version = 0;

		private T current = default;

		public T Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(List<T> list)
		{
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool MoveNextRare()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}
	}

	private const int _defaultCapacity = 4;

	private T[] _items;

	private int _size;

	private int _version;

	[NonSerialized]
	private object _syncRoot;

	private static readonly T[] _emptyArray;

	public int Capacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Count => 0;

	bool IList.IsFixedSize => false;

	bool ICollection<T>.IsReadOnly => false;

	bool IList.IsReadOnly => false;

	object ICollection.SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T get_Item(int index)
	{
		return default;
	}

	public void set_Item(int index, T value)
	{
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	public List()
	{
	}

	public List(int capacity)
	{
	}

	public List(IEnumerable<T> collection)
	{
	}

	private static bool IsCompatibleObject(object value)
	{
		return false;
	}

	public void Add(T item)
	{
	}

	int IList.Add(object item)
	{
		return 0;
	}

	public void AddRange(IEnumerable<T> collection)
	{
	}

	public ReadOnlyCollection<T> AsReadOnly()
	{
		return null;
	}

	public int BinarySearch(int index, int count, T item, IComparer<T> comparer)
	{
		return 0;
	}

	public int BinarySearch(T item, IComparer<T> comparer)
	{
		return 0;
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	bool IList.Contains(object item)
	{
		return false;
	}

	public List<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
	{
		return null;
	}

	public void CopyTo(T[] array)
	{
	}

	void ICollection.CopyTo(Array array, int arrayIndex)
	{
	}

	public void CopyTo(int index, T[] array, int arrayIndex, int count)
	{
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	private void EnsureCapacity(int min)
	{
	}

	public bool Exists(Predicate<T> match)
	{
		return false;
	}

	public T Find(Predicate<T> match)
	{
		return default;
	}

	public List<T> FindAll(Predicate<T> match)
	{
		return null;
	}

	public int FindIndex(Predicate<T> match)
	{
		return 0;
	}

	public int FindIndex(int startIndex, int count, Predicate<T> match)
	{
		return 0;
	}

	public int FindLastIndex(Predicate<T> match)
	{
		return 0;
	}

	public int FindLastIndex(int startIndex, int count, Predicate<T> match)
	{
		return 0;
	}

	public void ForEach(Action<T> action)
	{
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

	public List<T> GetRange(int index, int count)
	{
		return null;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	int IList.IndexOf(object item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	void IList.Insert(int index, object item)
	{
	}

	public void InsertRange(int index, IEnumerable<T> collection)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	void IList.Remove(object item)
	{
	}

	public int RemoveAll(Predicate<T> match)
	{
		return 0;
	}

	public void RemoveAt(int index)
	{
	}

	public void RemoveRange(int index, int count)
	{
	}

	public void Reverse()
	{
	}

	public void Reverse(int index, int count)
	{
	}

	public void Sort()
	{
	}

	public void Sort(IComparer<T> comparer)
	{
	}

	public void Sort(int index, int count, IComparer<T> comparer)
	{
	}

	public void Sort(Comparison<T> comparison)
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public void TrimExcess()
	{
	}
}

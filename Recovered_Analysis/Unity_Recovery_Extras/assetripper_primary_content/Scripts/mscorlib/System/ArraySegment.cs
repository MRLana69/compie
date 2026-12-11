using System.Collections;
using System.Collections.Generic;

namespace System;

[Serializable]
public struct ArraySegment<T>(T[] array, int offset, int count) : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[Serializable]
	private sealed class ArraySegmentEnumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private T[] _array;

		private int _start;

		private int _end;

		private int _current;

		public T Current => default;

		object IEnumerator.Current => null;

		internal ArraySegmentEnumerator(ArraySegment<T> arraySegment)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public void Dispose()
		{
		}
	}

	private T[] _array = null;

	private int _offset = 0;

	private int _count = 0;

	public T[] Array => null;

	public int Offset => 0;

	public int Count => 0;

	// C# has no syntax for parameterized property 'System.Collections.Generic.IList<T>.Item'.
	T IList<T>.get_Item(int index)
	{
		return default;
	}

	void IList<T>.set_Item(int index, T value)
	{
	}

	// C# has no syntax for parameterized property 'System.Collections.Generic.IReadOnlyList<T>.Item'.
	T IReadOnlyList<T>.get_Item(int index)
	{
		return default;
	}

	bool ICollection<T>.IsReadOnly => false;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ArraySegment<T> obj)
	{
		return false;
	}

	int IList<T>.IndexOf(T item)
	{
		return 0;
	}

	void IList<T>.Insert(int index, T item)
	{
	}

	void IList<T>.RemoveAt(int index)
	{
	}

	void ICollection<T>.Add(T item)
	{
	}

	void ICollection<T>.Clear()
	{
	}

	bool ICollection<T>.Contains(T item)
	{
		return false;
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
	}

	bool ICollection<T>.Remove(T item)
	{
		return false;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}

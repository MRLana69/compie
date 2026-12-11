using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Collections.Concurrent;

[Serializable]
public class ConcurrentQueue<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	private sealed class Segment
	{
		[StructLayout((LayoutKind)3)]
		internal struct Slot
		{
			public T Item;

			public int SequenceNumber;
		}

		internal readonly Slot[] _slots;

		internal readonly int _slotsMask;

		internal PaddedHeadAndTail _headAndTail;

		internal bool _preservedForObservation;

		internal bool _frozenForEnqueues;

		internal Segment _nextSegment;

		internal int Capacity => 0;

		internal int FreezeOffset => 0;

		public Segment(int boundedLength)
		{
		}

		internal void EnsureFrozenForEnqueues()
		{
		}

		public bool TryDequeue(out T item)
		{
			item = default;
			return false;
		}

		public bool TryEnqueue(T item)
		{
			return false;
		}
	}

	private const int InitialSegmentLength = 32;

	private const int MaxSegmentLength = 1048576;

	private object _crossSegmentLock;

	private Segment _tail;

	private Segment _head;

	object ICollection.SyncRoot => null;

	public int Count => 0;

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public T[] ToArray()
	{
		return null;
	}

	private static int GetCount(Segment s, int head, int tail)
	{
		return 0;
	}

	private static long GetCount(Segment head, int headHead, Segment tail, int tailTail)
	{
		return 0L;
	}

	public void CopyTo(T[] array, int index)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	private void SnapForObservation(out Segment head, out int headHead, out Segment tail, out int tailTail)
	{
		head = null;
		headHead = default;
		tail = null;
		tailTail = default;
	}

	private T GetItemWhenAvailable(Segment segment, int i)
	{
		return default;
	}

	private IEnumerator<T> Enumerate(Segment head, int headHead, Segment tail, int tailTail)
	{
		return null;
	}

	public void Enqueue(T item)
	{
	}

	private void EnqueueSlow(T item)
	{
	}

	public bool TryDequeue(out T result)
	{
		result = default;
		return false;
	}

	private bool TryDequeueSlow(out T item)
	{
		item = default;
		return false;
	}
}

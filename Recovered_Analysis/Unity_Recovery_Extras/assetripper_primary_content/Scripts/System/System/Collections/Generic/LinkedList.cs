using System.Runtime.Serialization;

namespace System.Collections.Generic;

[Serializable]
public class LinkedList<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
	[Serializable]
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
	{
		private LinkedList<T> _list = null;

		private LinkedListNode<T> _node = null;

		private int _version = 0;

		private T _current = default;

		private int _index = 0;

		public T Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(LinkedList<T> list)
		{
		}

		private Enumerator(SerializationInfo info, StreamingContext context)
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

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}
	}

	internal LinkedListNode<T> head;

	internal int count;

	internal int version;

	private object _syncRoot;

	private SerializationInfo _siInfo;

	private const string VersionName = "Version";

	private const string CountName = "Count";

	private const string ValuesName = "Data";

	public int Count => 0;

	public LinkedListNode<T> First => null;

	public LinkedListNode<T> Last => null;

	bool ICollection<T>.IsReadOnly => false;

	object ICollection.SyncRoot => null;

	public LinkedList()
	{
	}

	public LinkedList(IEnumerable<T> collection)
	{
	}

	protected LinkedList(SerializationInfo info, StreamingContext context)
	{
	}

	void ICollection<T>.Add(T value)
	{
	}

	public void AddBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
	{
	}

	public LinkedListNode<T> AddFirst(T value)
	{
		return null;
	}

	public void AddFirst(LinkedListNode<T> node)
	{
	}

	public LinkedListNode<T> AddLast(T value)
	{
		return null;
	}

	public void AddLast(LinkedListNode<T> node)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T value)
	{
		return false;
	}

	public void CopyTo(T[] array, int index)
	{
	}

	public LinkedListNode<T> Find(T value)
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	public bool Remove(T value)
	{
		return false;
	}

	public void Remove(LinkedListNode<T> node)
	{
	}

	public void RemoveFirst()
	{
	}

	public void RemoveLast()
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void OnDeserialization(object sender)
	{
	}

	private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
	{
	}

	private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode)
	{
	}

	internal void InternalRemoveNode(LinkedListNode<T> node)
	{
	}

	internal void ValidateNewNode(LinkedListNode<T> node)
	{
	}

	internal void ValidateNode(LinkedListNode<T> node)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}

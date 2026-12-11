using System.Collections;
using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public class DoubleLinkedList<T> : IEnumerable<T>, IEnumerable where T : class, ILink<T>
	{
		private DoubleLinkedListEnumerator<T> _doubleLinkedListEnumerator;

		private T _firstLink;

		private T _lastLink;

		public int Count { get; private set; }

		public void AddFirst(T linkToAdd)
		{
		}

		public void AddLast(T linkToAdd)
		{
		}

		public void Append(DoubleLinkedList<T> listToAppend)
		{
		}

		public bool Contains(T linkToFind)
		{
			return false;
		}

		public void Remove(T linkToRemove)
		{
		}

		public T RemoveFirst()
		{
			return null;
		}

		public T RemoveLast()
		{
			return null;
		}

		public T PeekFirst()
		{
			return null;
		}

		public T PeekLast()
		{
			return null;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}

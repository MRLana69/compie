using System;
using System.Collections;
using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public class DoubleLinkedListEnumerator<T> : IEnumerator<T>, IEnumerator, IDisposable where T : class, ILink<T>
	{
		private bool _isReset;

		private T _currentElement;

		private DoubleLinkedList<T> _list;

		public T Current => null;

		object IEnumerator.Current => null;

		internal DoubleLinkedListEnumerator(DoubleLinkedList<T> list)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
		}
	}
}

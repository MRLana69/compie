using System;
using System.Collections;
using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public class ReadOnlyDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		private readonly IDictionary<TKey, TValue> _dictionary;

		public ICollection<TKey> Keys => null;

		public ICollection<TValue> Values => null;

		public TValue this[TKey key]
		{
			get => default;
			set => throw ReadOnlyException();
		}

		public int Count => 0;

		public bool IsReadOnly => false;

		public ReadOnlyDictionary(IDictionary<TKey, TValue> dictionary)
		{
		}

		void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
		{
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		bool IDictionary<TKey, TValue>.Remove(TKey key)
		{
			return false;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			value = default;
			return false;
		}

		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
		{
		}

		void ICollection<KeyValuePair<TKey, TValue>>.Clear()
		{
		}

		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private static Exception ReadOnlyException()
		{
			return new NotSupportedException("This dictionary is read-only.");
		}
	}
}

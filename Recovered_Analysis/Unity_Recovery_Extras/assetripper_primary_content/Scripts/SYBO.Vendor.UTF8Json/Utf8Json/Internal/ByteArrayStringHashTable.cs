using System;
using System.Collections;
using System.Collections.Generic;

namespace Utf8Json.Internal;

internal class ByteArrayStringHashTable<T> : IEnumerable<KeyValuePair<string, T>>, IEnumerable
{
	private struct Entry
	{
		public byte[] Key;

		public T Value;

		public override string ToString()
		{
			return null;
		}
	}

	private readonly Entry[][] buckets;

	private readonly ulong indexFor;

	public ByteArrayStringHashTable(int capacity)
	{
	}

	public ByteArrayStringHashTable(int capacity, float loadFactor)
	{
	}

	public void Add(byte[] key, T value)
	{
	}

	private bool TryAddInternal(byte[] key, T value)
	{
		return false;
	}

	public bool TryGetValue(ArraySegment<byte> key, out T value)
	{
		value = default;
		return false;
	}

	private static ulong ByteArrayGetHashCode(byte[] x, int offset, int count)
	{
		return 0uL;
	}

	private static int CalculateCapacity(int collectionSize, float loadFactor)
	{
		return 0;
	}

	public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}

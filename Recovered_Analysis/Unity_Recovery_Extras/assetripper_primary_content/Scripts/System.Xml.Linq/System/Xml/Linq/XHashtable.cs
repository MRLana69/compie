namespace System.Xml.Linq;

internal sealed class XHashtable<TValue>
{
	public delegate string ExtractKeyDelegate(TValue value);

	private sealed class XHashtableState
	{
		private struct Entry
		{
			public TValue Value;

			public int HashCode;

			public int Next;
		}

		private int[] buckets;

		private Entry[] entries;

		private int numEntries;

		private ExtractKeyDelegate extractKey;

		public XHashtableState(ExtractKeyDelegate extractKey, int capacity)
		{
		}

		public XHashtableState Resize()
		{
			return null;
		}

		public bool TryGetValue(string key, int index, int count, out TValue value)
		{
			value = default;
			return false;
		}

		public bool TryAdd(TValue value, out TValue newValue)
		{
			newValue = default;
			return false;
		}

		private bool FindEntry(int hashCode, string key, int index, int count, ref int entryIndex)
		{
			return false;
		}

		private static int ComputeHashCode(string key, int index, int count)
		{
			return 0;
		}
	}

	private XHashtableState state;

	public XHashtable(ExtractKeyDelegate extractKey, int capacity)
	{
	}

	public bool TryGetValue(string key, int index, int count, out TValue value)
	{
		value = default;
		return false;
	}

	public TValue Add(TValue value)
	{
		return default;
	}
}

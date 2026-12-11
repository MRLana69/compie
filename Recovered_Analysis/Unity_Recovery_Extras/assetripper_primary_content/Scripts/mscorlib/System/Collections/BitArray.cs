namespace System.Collections;

[Serializable]
public sealed class BitArray : ICollection, IEnumerable, ICloneable
{
	[Serializable]
	private class BitArrayEnumeratorSimple : IEnumerator, ICloneable
	{
		private BitArray bitarray;

		private int index;

		private int version;

		private bool currentElement;

		public virtual object Current => null;

		internal BitArrayEnumeratorSimple(BitArray bitarray)
		{
		}

		public object Clone()
		{
			return null;
		}

		public virtual bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private int[] m_array;

	private int m_length;

	private int _version;

	[NonSerialized]
	private object _syncRoot;

	// C# has no syntax for parameterized property 'Item'.
	public bool get_Item(int index)
	{
		return false;
	}

	public void set_Item(int index, bool value)
	{
	}

	public int Length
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

	public object SyncRoot => null;

	private BitArray()
	{
	}

	public BitArray(int length)
	{
	}

	public BitArray(int length, bool defaultValue)
	{
	}

	public BitArray(bool[] values)
	{
	}

	public BitArray(int[] values)
	{
	}

	public bool Get(int index)
	{
		return false;
	}

	public void Set(int index, bool value)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public object Clone()
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	private static int GetArrayLength(int n, int div)
	{
		return 0;
	}
}

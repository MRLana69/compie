using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Firebase;

internal class CharVector : IDisposable, IEnumerable, IList<byte>, ICollection<byte>, IEnumerable<byte>
{
	public sealed class CharVectorEnumerator : IEnumerator, IEnumerator<byte>, IDisposable
	{
		private CharVector collectionRef;

		private int currentIndex;

		private object currentObject;

		private int currentSize;

		object IEnumerator.Current => null;

		public byte Current => 0;

		public CharVectorEnumerator(CharVector collection)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}
	}

	private HandleRef swigCPtr;

	protected bool swigCMemOwn;

	public bool IsReadOnly => false;

	// C# has no syntax for parameterized property 'Item'.
	public byte get_Item(int index)
	{
		return 0;
	}

	public void set_Item(int index, byte value)
	{
	}

	public int Count => 0;

	internal CharVector(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~CharVector()
	{
	}

	public virtual void Dispose()
	{
	}

	public void CopyTo(byte[] array)
	{
	}

	public void CopyTo(byte[] array, int arrayIndex)
	{
	}

	public void CopyTo(int index, byte[] array, int arrayIndex, int count)
	{
	}

	IEnumerator<byte> IEnumerable<byte>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Clear()
	{
	}

	public void Add(byte x)
	{
	}

	private uint size()
	{
		return 0u;
	}

	private byte getitemcopy(int index)
	{
		return 0;
	}

	private byte getitem(int index)
	{
		return 0;
	}

	private void setitem(int index, byte val)
	{
	}

	public void Insert(int index, byte x)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public bool Contains(byte value)
	{
		return false;
	}

	public int IndexOf(byte value)
	{
		return 0;
	}

	public bool Remove(byte value)
	{
		return false;
	}
}

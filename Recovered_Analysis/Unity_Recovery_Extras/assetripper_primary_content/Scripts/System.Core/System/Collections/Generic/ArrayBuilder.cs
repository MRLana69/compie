namespace System.Collections.Generic;

internal struct ArrayBuilder<T>(int capacity)
{
	private T[] _array = null;

	private int _count = 0;

	public int Capacity => 0;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public T get_Item(int index)
	{
		return default;
	}

	public void Add(T item)
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public void UncheckedAdd(T item)
	{
	}

	private void EnsureCapacity(int minimum)
	{
	}
}

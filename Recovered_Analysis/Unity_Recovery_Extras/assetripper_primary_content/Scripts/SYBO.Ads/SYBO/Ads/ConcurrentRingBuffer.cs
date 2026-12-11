namespace SYBO.Ads;

public class ConcurrentRingBuffer<T>
{
	private readonly T[] _entries;

	private readonly int _modMask;

	private Volatile.PaddedLong _consumerCursor;

	private Volatile.PaddedLong _producerCursor;

	public int Capacity => 0;

	// C# has no syntax for parameterized property 'Item'.
	public T get_Item(long index)
	{
		return default;
	}

	public void set_Item(long index, T value)
	{
	}

	public int Count => 0;

	public ConcurrentRingBuffer(int capacity)
	{
	}

	public T Dequeue()
	{
		return default;
	}

	public bool TryDequeue(out T obj)
	{
		obj = default;
		return false;
	}

	public void Enqueue(T item)
	{
	}

	private static int NextPowerOfTwo(int x)
	{
		return 0;
	}
}

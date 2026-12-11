namespace Utf8Json.Internal;

public struct ArrayBuffer<T>(int initialSize)
{
	public T[] Buffer = null;

	public int Size = 0;

	public void Add(T value)
	{
	}

	public T[] ToArray()
	{
		return null;
	}
}

namespace TMPro;

public struct TMP_TextProcessingStack<T>
{
	public T[] itemStack = null;

	public int index = 0;

	private T m_DefaultItem = default;

	private int m_Capacity = 0;

	private int m_RolloverSize = 0;

	private int m_Count = 0;

	private const int k_DefaultCapacity = 4;

	public int Count => 0;

	public T current => default;

	public int rolloverSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public TMP_TextProcessingStack(T[] stack)
	{
	}

	public TMP_TextProcessingStack(int capacity)
	{
	}

	public TMP_TextProcessingStack(int capacity, int rolloverSize)
	{
	}

	internal static void SetDefault(TMP_TextProcessingStack<T>[] stack, T item)
	{
	}

	public void Clear()
	{
	}

	public void SetDefault(T item)
	{
	}

	public void Add(T item)
	{
	}

	public T Remove()
	{
		return default;
	}

	public void Push(T item)
	{
	}

	public T Pop()
	{
		return default;
	}

	public T Peek()
	{
		return default;
	}

	public T CurrentItem()
	{
		return default;
	}

	public T PreviousItem()
	{
		return default;
	}
}

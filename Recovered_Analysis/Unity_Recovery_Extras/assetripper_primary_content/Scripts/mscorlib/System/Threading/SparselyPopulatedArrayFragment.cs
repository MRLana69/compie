namespace System.Threading;

internal class SparselyPopulatedArrayFragment<T> where T : class
{
	internal readonly T[] m_elements;

	internal int m_freeCount;

	internal SparselyPopulatedArrayFragment<T> m_next;

	internal SparselyPopulatedArrayFragment<T> m_prev;

	// C# has no syntax for parameterized property 'Item'.
	internal T get_Item(int index)
	{
		return null;
	}

	internal int Length => 0;

	internal SparselyPopulatedArrayFragment<T> Prev => null;

	internal SparselyPopulatedArrayFragment(int size)
	{
	}

	internal SparselyPopulatedArrayFragment(int size, SparselyPopulatedArrayFragment<T> prev)
	{
	}

	internal T SafeAtomicRemove(int index, T expectedElement)
	{
		return null;
	}
}

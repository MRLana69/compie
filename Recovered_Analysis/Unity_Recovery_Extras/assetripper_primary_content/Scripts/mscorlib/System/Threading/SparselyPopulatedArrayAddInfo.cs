namespace System.Threading;

internal struct SparselyPopulatedArrayAddInfo<T> where T : class
{
	private SparselyPopulatedArrayFragment<T> m_source = null;

	private int m_index = 0;

	internal SparselyPopulatedArrayFragment<T> Source => null;

	internal int Index => 0;

	internal SparselyPopulatedArrayAddInfo(SparselyPopulatedArrayFragment<T> source, int index)
	{
	}
}

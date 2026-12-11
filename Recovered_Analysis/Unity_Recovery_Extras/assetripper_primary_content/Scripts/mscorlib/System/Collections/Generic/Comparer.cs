namespace System.Collections.Generic;

[Serializable]
public abstract class Comparer<T> : IComparer, IComparer<T>
{
	private static Comparer<T> defaultComparer;

	public static Comparer<T> Default => null;

	private static Comparer<T> CreateComparer()
	{
		return null;
	}

	public abstract int Compare(T x, T y);

	int IComparer.Compare(object x, object y)
	{
		return 0;
	}
}

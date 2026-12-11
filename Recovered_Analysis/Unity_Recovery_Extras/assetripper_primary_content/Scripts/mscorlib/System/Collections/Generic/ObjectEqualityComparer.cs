namespace System.Collections.Generic;

internal sealed class ObjectEqualityComparer : IEqualityComparer
{
	internal static readonly ObjectEqualityComparer Default;

	private ObjectEqualityComparer()
	{
	}

	int IEqualityComparer.GetHashCode(object obj)
	{
		return 0;
	}

	bool IEqualityComparer.Equals(object x, object y)
	{
		return false;
	}
}
[Serializable]
internal class ObjectEqualityComparer<T> : EqualityComparer<T>
{
	public override bool Equals(T x, T y)
	{
		return false;
	}

	public override int GetHashCode(T obj)
	{
		return 0;
	}

	internal override int IndexOf(T[] array, T value, int startIndex, int count)
	{
		return 0;
	}

	internal override int LastIndexOf(T[] array, T value, int startIndex, int count)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

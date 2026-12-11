using System.Collections;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 1)]
public struct ValueTuple : IEquatable<ValueTuple>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple>
{
	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ValueTuple other)
	{
		return false;
	}

	bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
	{
		return false;
	}

	int IComparable.CompareTo(object other)
	{
		return 0;
	}

	public int CompareTo(ValueTuple other)
	{
		return 0;
	}

	int IStructuralComparable.CompareTo(object other, IComparer comparer)
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	internal static int CombineHashCodes(int h1, int h2)
	{
		return 0;
	}

	internal static int CombineHashCodes(int h1, int h2, int h3)
	{
		return 0;
	}

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4)
	{
		return 0;
	}

	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5)
	{
		return 0;
	}
}
[Serializable]
[StructLayout((LayoutKind)3)]
public struct ValueTuple<T1, T2>(T1 item1, T2 item2) : IEquatable<ValueTuple<T1, T2>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2>>
{
	public T1 Item1 = default;

	public T2 Item2 = default;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ValueTuple<T1, T2> other)
	{
		return false;
	}

	bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
	{
		return false;
	}

	int IComparable.CompareTo(object other)
	{
		return 0;
	}

	public int CompareTo(ValueTuple<T1, T2> other)
	{
		return 0;
	}

	int IStructuralComparable.CompareTo(object other, IComparer comparer)
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
	{
		return 0;
	}

	private int GetHashCodeCore(IEqualityComparer comparer)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
[Serializable]
[StructLayout((LayoutKind)3)]
public struct ValueTuple<T1, T2, T3>(T1 item1, T2 item2, T3 item3) : IEquatable<ValueTuple<T1, T2, T3>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2, T3>>
{
	public T1 Item1 = default;

	public T2 Item2 = default;

	public T3 Item3 = default;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ValueTuple<T1, T2, T3> other)
	{
		return false;
	}

	bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
	{
		return false;
	}

	int IComparable.CompareTo(object other)
	{
		return 0;
	}

	public int CompareTo(ValueTuple<T1, T2, T3> other)
	{
		return 0;
	}

	int IStructuralComparable.CompareTo(object other, IComparer comparer)
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
	{
		return 0;
	}

	private int GetHashCodeCore(IEqualityComparer comparer)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
[Serializable]
[StructLayout((LayoutKind)3)]
public struct ValueTuple<T1, T2, T3, T4>(T1 item1, T2 item2, T3 item3, T4 item4) : IEquatable<ValueTuple<T1, T2, T3, T4>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2, T3, T4>>
{
	public T1 Item1 = default;

	public T2 Item2 = default;

	public T3 Item3 = default;

	public T4 Item4 = default;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ValueTuple<T1, T2, T3, T4> other)
	{
		return false;
	}

	bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
	{
		return false;
	}

	int IComparable.CompareTo(object other)
	{
		return 0;
	}

	public int CompareTo(ValueTuple<T1, T2, T3, T4> other)
	{
		return 0;
	}

	int IStructuralComparable.CompareTo(object other, IComparer comparer)
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
	{
		return 0;
	}

	private int GetHashCodeCore(IEqualityComparer comparer)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
[Serializable]
[StructLayout((LayoutKind)3)]
public struct ValueTuple<T1, T2, T3, T4, T5>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5) : IEquatable<ValueTuple<T1, T2, T3, T4, T5>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2, T3, T4, T5>>
{
	public T1 Item1 = default;

	public T2 Item2 = default;

	public T3 Item3 = default;

	public T4 Item4 = default;

	public T5 Item5 = default;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ValueTuple<T1, T2, T3, T4, T5> other)
	{
		return false;
	}

	bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
	{
		return false;
	}

	int IComparable.CompareTo(object other)
	{
		return 0;
	}

	public int CompareTo(ValueTuple<T1, T2, T3, T4, T5> other)
	{
		return 0;
	}

	int IStructuralComparable.CompareTo(object other, IComparer comparer)
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
	{
		return 0;
	}

	private int GetHashCodeCore(IEqualityComparer comparer)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}

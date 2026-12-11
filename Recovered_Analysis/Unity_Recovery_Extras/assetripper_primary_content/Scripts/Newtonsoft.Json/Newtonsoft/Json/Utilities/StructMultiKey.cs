using System;

namespace Newtonsoft.Json.Utilities;

internal readonly struct StructMultiKey<T1, T2>(T1 v1, T2 v2) : IEquatable<StructMultiKey<T1, T2>>
{
	public readonly T1 Value1 = default;

	public readonly T2 Value2 = default;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(StructMultiKey<T1, T2> other)
	{
		return false;
	}
}

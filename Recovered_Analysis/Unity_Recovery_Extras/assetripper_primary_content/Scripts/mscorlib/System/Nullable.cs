using System.Diagnostics;

namespace System;

public static class Nullable
{
	public static Type GetUnderlyingType(Type nullableType)
	{
		return null;
	}
}
[Serializable]
[DebuggerStepThrough]
public struct Nullable<T>(T value) where T : struct
{
	internal T value = default;

	internal bool has_value = false;

	public bool HasValue => false;

	public T Value => default;

	public override bool Equals(object other)
	{
		return false;
	}

	private bool Equals(T? other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public T GetValueOrDefault()
	{
		return default;
	}

	public T GetValueOrDefault(T defaultValue)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	private static object Box(T? o)
	{
		return null;
	}

	private static T? Unbox(object o)
	{
		return null;
	}
}

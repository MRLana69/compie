using System;
using System.Collections.Generic;

public static class ListExtensions
{
	public static void RemoveUnorderedAt<T>(this List<T> list, int index)
	{
	}

	public static bool RemoveUnordered<T>(this List<T> list, T element)
	{
		return false;
	}

	public static void Shuffle<T>(this IList<T> list)
	{
	}

	public static bool ContainsElement<T>(this T[] list, T element)
	{
		return false;
	}

	public static void Dispose<T>(this List<T> list) where T : IDisposable
	{
	}

	public static T ElementAtOrDefault<T>(this List<T> list, int index, T @default = default(T))
	{
		return default;
	}
}

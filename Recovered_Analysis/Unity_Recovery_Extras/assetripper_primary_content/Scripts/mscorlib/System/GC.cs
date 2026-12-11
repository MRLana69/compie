using System.Runtime.CompilerServices;

namespace System;

public static class GC
{
	internal static readonly object EPHEMERON_TOMBSTONE;

	private static int GetCollectionCount(int generation)
	{
		return 0;
	}

	internal static void register_ephemeron_array(Ephemeron[] array)
	{
	}

	private static object get_ephemeron_tombstone()
	{
		return null;
	}

	public static int CollectionCount(int generation)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void KeepAlive(object obj)
	{
	}

	private static void _SuppressFinalize(object o)
	{
	}

	public static void SuppressFinalize(object obj)
	{
	}

	private static void _ReRegisterForFinalize(object o)
	{
	}

	public static void ReRegisterForFinalize(object obj)
	{
	}
}

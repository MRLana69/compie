using System;
using UnityEngine.Bindings;

namespace Unity.Collections.LowLevel.Unsafe;

public static class UnsafeUtility
{
	private struct AlignOfHelper<T> where T : struct
	{
		public byte dummy;

		public T data;
	}

	public static bool IsBlittable<T>() where T : struct
	{
		return false;
	}

	[UnityEngine.Bindings.ThreadSafe]
	public unsafe static void* Malloc(long size, int alignment, Allocator allocator)
	{
		return null;
	}

	[UnityEngine.Bindings.ThreadSafe]
	public unsafe static void Free(void* memory, Allocator allocator)
	{
	}

	[UnityEngine.Bindings.ThreadSafe]
	public static bool IsBlittable(Type type)
	{
		return false;
	}

	private static bool IsBlittableValueType(Type t)
	{
		return false;
	}

	private static string GetReasonForTypeNonBlittableImpl(Type t, string name)
	{
		return null;
	}

	internal static bool IsArrayBlittable(Array arr)
	{
		return false;
	}

	internal static bool IsGenericListBlittable<T>() where T : struct
	{
		return false;
	}

	internal static string GetReasonForArrayNonBlittable(Array arr)
	{
		return null;
	}

	internal static string GetReasonForGenericListNonBlittable<T>() where T : struct
	{
		return null;
	}

	public static int AlignOf<T>() where T : struct
	{
		return 0;
	}

	public unsafe static T ReadArrayElement<T>(void* source, int index)
	{
		return default;
	}

	public unsafe static T ReadArrayElementWithStride<T>(void* source, int index, int stride)
	{
		return default;
	}

	public unsafe static void WriteArrayElement<T>(void* destination, int index, T value)
	{
	}

	public static int SizeOf<T>() where T : struct
	{
		return 0;
	}
}

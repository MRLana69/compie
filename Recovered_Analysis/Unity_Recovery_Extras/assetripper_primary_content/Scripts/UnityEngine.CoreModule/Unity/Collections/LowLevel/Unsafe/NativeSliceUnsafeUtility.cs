namespace Unity.Collections.LowLevel.Unsafe;

public static class NativeSliceUnsafeUtility
{
	public unsafe static void* GetUnsafePtr<T>(this NativeSlice<T> nativeSlice) where T : struct
	{
		return null;
	}

	public unsafe static void* GetUnsafeReadOnlyPtr<T>(this NativeSlice<T> nativeSlice) where T : struct
	{
		return null;
	}
}

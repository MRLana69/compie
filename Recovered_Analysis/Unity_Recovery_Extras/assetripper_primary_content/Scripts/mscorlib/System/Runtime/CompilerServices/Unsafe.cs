namespace System.Runtime.CompilerServices;

internal static class Unsafe
{
	public static ref T Add<T>(ref T source, int elementOffset)
	{
		throw null;
	}

	public static ref T AddByteOffset<T>(ref T source, IntPtr byteOffset)
	{
		throw null;
	}

	public static T As<T>(object o) where T : class
	{
		return null;
	}

	public unsafe static ref T AsRef<T>(void* source)
	{
		throw null;
	}

	public static IntPtr ByteOffset<T>(ref T origin, ref T target)
	{
		return (IntPtr)0;
	}
}

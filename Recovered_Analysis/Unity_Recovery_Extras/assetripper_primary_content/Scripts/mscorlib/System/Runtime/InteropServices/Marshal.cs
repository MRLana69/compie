using System.Security;

namespace System.Runtime.InteropServices;

public static class Marshal
{
	public static readonly int SystemMaxDBCSCharSize;

	public static readonly int SystemDefaultCharSize;

	public static IntPtr AllocCoTaskMem(int cb)
	{
		return (IntPtr)0;
	}

	public static IntPtr AllocHGlobal(IntPtr cb)
	{
		return (IntPtr)0;
	}

	public static IntPtr AllocHGlobal(int cb)
	{
		return (IntPtr)0;
	}

	internal static void copy_to_unmanaged(Array source, int startIndex, IntPtr destination, int length)
	{
	}

	internal static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length)
	{
	}

	public static void Copy(byte[] source, int startIndex, IntPtr destination, int length)
	{
	}

	public static void Copy(IntPtr source, byte[] destination, int startIndex, int length)
	{
	}

	public static void Copy(IntPtr source, char[] destination, int startIndex, int length)
	{
	}

	public static void FreeBSTR(IntPtr ptr)
	{
	}

	public static void FreeHGlobal(IntPtr hglobal)
	{
	}

	private static void ClearUnicode(IntPtr ptr)
	{
	}

	public static void ZeroFreeGlobalAllocUnicode(IntPtr s)
	{
	}

	public static int GetHRForException(Exception e)
	{
		return 0;
	}

	public static int GetLastWin32Error()
	{
		return 0;
	}

	public static string PtrToStringAnsi(IntPtr ptr)
	{
		return null;
	}

	public static string PtrToStringUni(IntPtr ptr)
	{
		return null;
	}

	public static object PtrToStructure(IntPtr ptr, Type structureType)
	{
		return null;
	}

	public static T PtrToStructure<T>(IntPtr ptr)
	{
		return default;
	}

	public static short ReadInt16(IntPtr ptr, int ofs)
	{
		return 0;
	}

	public static int ReadInt32(IntPtr ptr)
	{
		return 0;
	}

	public static long ReadInt64(IntPtr ptr)
	{
		return 0L;
	}

	public static IntPtr ReadIntPtr(IntPtr ptr)
	{
		return (IntPtr)0;
	}

	private static int ReleaseInternal(IntPtr pUnk)
	{
		return 0;
	}

	public static int Release(IntPtr pUnk)
	{
		return 0;
	}

	public static int SizeOf(object structure)
	{
		return 0;
	}

	public static int SizeOf(Type t)
	{
		return 0;
	}

	public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s)
	{
		return (IntPtr)0;
	}

	public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
	{
		return (IntPtr)0;
	}

	public static void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld)
	{
	}

	public static void StructureToPtr<T>(T structure, IntPtr ptr, bool fDeleteOld)
	{
	}

	public static IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index)
	{
		return (IntPtr)0;
	}

	public static IntPtr UnsafeAddrOfPinnedArrayElement<T>(T[] arr, int index)
	{
		return (IntPtr)0;
	}

	public static void WriteInt16(IntPtr ptr, int ofs, short val)
	{
	}

	private static IntPtr GetFunctionPointerForDelegateInternal(Delegate d)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetFunctionPointerForDelegate<TDelegate>(TDelegate d)
	{
		return (IntPtr)0;
	}
}

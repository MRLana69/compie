namespace System.Runtime.InteropServices;

[MonoTODO]
public struct GCHandle
{
	private int handle = 0;

	public bool IsAllocated => false;

	public object Target
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private GCHandle(IntPtr h)
	{
	}

	private GCHandle(object obj)
	{
	}

	internal GCHandle(object value, GCHandleType type)
	{
	}

	public IntPtr AddrOfPinnedObject()
	{
		return (IntPtr)0;
	}

	public static GCHandle Alloc(object value)
	{
		return default;
	}

	public static GCHandle Alloc(object value, GCHandleType type)
	{
		return default;
	}

	public void Free()
	{
	}

	public static explicit operator IntPtr(GCHandle value)
	{
		return (IntPtr)0;
	}

	public static explicit operator GCHandle(IntPtr value)
	{
		return default;
	}

	private static bool CheckCurrentDomain(int handle)
	{
		return false;
	}

	private static object GetTarget(int handle)
	{
		return null;
	}

	private static int GetTargetHandle(object obj, int handle, GCHandleType type)
	{
		return 0;
	}

	private static void FreeHandle(int handle)
	{
	}

	private static IntPtr GetAddrOfPinnedObject(int handle)
	{
		return (IntPtr)0;
	}

	public static bool operator ==(GCHandle a, GCHandle b)
	{
		return false;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static GCHandle FromIntPtr(IntPtr value)
	{
		return default;
	}

	public static IntPtr ToIntPtr(GCHandle value)
	{
		return (IntPtr)0;
	}
}

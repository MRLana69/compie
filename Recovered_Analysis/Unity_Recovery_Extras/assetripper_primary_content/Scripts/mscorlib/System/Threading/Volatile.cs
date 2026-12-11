namespace System.Threading;

public static class Volatile
{
	public static bool Read(ref bool location)
	{
		return false;
	}

	public static int Read(ref int location)
	{
		return 0;
	}

	public static T Read<T>(ref T location) where T : class
	{
		return null;
	}

	public static void Write(ref bool location, bool value)
	{
	}

	public static void Write(ref int location, int value)
	{
	}

	public static void Write<T>(ref T location, T value) where T : class
	{
	}
}

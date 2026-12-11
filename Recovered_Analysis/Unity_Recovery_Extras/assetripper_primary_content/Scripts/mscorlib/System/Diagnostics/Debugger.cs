namespace System.Diagnostics;

[MonoTODO]
public sealed class Debugger
{
	public static readonly string DefaultCategory;

	public static bool IsAttached => false;

	private static bool IsAttached_internal()
	{
		return false;
	}

	public static void NotifyOfCrossThreadDependency()
	{
	}
}

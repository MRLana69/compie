using System;

namespace Mono;

public static class Runtime
{
	private static void mono_runtime_install_handlers()
	{
	}

	public static void InstallSignalHandlers()
	{
	}

	private static void mono_runtime_cleanup_handlers()
	{
	}

	public static void RemoveSignalHandlers()
	{
	}

	public static string GetDisplayName()
	{
		return null;
	}

	private static string GetNativeStackTrace(Exception exception)
	{
		return null;
	}

	public static bool SetGCAllowSynchronousMajor(bool flag)
	{
		return false;
	}
}

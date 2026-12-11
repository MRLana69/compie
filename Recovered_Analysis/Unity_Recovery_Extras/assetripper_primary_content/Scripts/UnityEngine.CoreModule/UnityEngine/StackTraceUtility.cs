using System.Diagnostics;
using UnityEngine.Scripting;

namespace UnityEngine;

public static class StackTraceUtility
{
	private static string projectFolder;

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void SetProjectFolder(string folder)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public static string ExtractStackTrace()
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void ExtractStringFromExceptionInternal(object exceptiono, out string message, out string stackTrace)
	{
		message = null;
		stackTrace = null;
	}

	internal static string ExtractFormattedStackTrace(StackTrace stackTrace)
	{
		return null;
	}
}

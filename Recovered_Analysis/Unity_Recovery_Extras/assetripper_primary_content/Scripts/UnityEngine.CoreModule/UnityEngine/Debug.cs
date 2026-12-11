using System;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public class Debug
{
	internal static readonly ILogger s_DefaultLogger;

	internal static ILogger s_Logger;

	public static ILogger unityLogger => null;

	[UnityEngine.Bindings.NativeProperty]
	public static bool isDebugBuild => false;

	[ExcludeFromDocs]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration)
	{
	}

	[ExcludeFromDocs]
	public static void DrawLine(Vector3 start, Vector3 end, Color color)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest)
	{
	}

	[ExcludeFromDocs]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration)
	{
	}

	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void Break()
	{
	}

	[UnityEngine.Bindings.ThreadSafe]
	public unsafe static int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder)
	{
		return 0;
	}

	public static void Log(object message)
	{
	}

	public static void Log(object message, Object context)
	{
	}

	public static void LogFormat(string format, params object[] args)
	{
	}

	public static void LogFormat(LogType logType, LogOption logOptions, Object context, string format, params object[] args)
	{
	}

	public static void LogError(object message)
	{
	}

	public static void LogError(object message, Object context)
	{
	}

	public static void LogErrorFormat(string format, params object[] args)
	{
	}

	public static void LogErrorFormat(Object context, string format, params object[] args)
	{
	}

	public static void LogException(Exception exception)
	{
	}

	public static void LogException(Exception exception, Object context)
	{
	}

	public static void LogWarning(object message)
	{
	}

	public static void LogWarning(object message, Object context)
	{
	}

	public static void LogWarningFormat(string format, params object[] args)
	{
	}

	public static void LogWarningFormat(Object context, string format, params object[] args)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static bool CallOverridenDebugHandler(Exception exception, Object obj)
	{
		return false;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static bool IsLoggingEnabled()
	{
		return false;
	}

	private static void DrawLine_Injected(ref Vector3 start, ref Vector3 end, ref Color color, float duration, bool depthTest)
	{
	}
}

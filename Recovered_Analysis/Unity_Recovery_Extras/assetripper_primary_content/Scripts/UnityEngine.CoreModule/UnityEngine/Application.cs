using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

public class Application
{
	public delegate void AdvertisingIdentifierCallback(string advertisingId, bool trackingEnabled, string errorMsg);

	public delegate void LowMemoryCallback();

	public delegate void LogCallback(string condition, string stackTrace, LogType type);

	[CompilerGenerated]
	private static LowMemoryCallback m_lowMemory;

	private static LogCallback s_LogCallbackHandler;

	private static LogCallback s_LogCallbackHandlerThreaded;

	[CompilerGenerated]
	private static Action<bool> focusChanged;

	[CompilerGenerated]
	private static Action<string> m_deepLinkActivated;

	[CompilerGenerated]
	private static Func<bool> wantsToQuit;

	[CompilerGenerated]
	private static Action m_quitting;

	[CompilerGenerated]
	private static Action unloading;

	private static LogCallback s_RegisterLogCallbackDeprecated;

	public static bool isPlaying
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
	}

	public static bool isFocused
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
	}

	public static bool isBatchMode
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
	}

	public static string dataPath
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string streamingAssetsPath
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string persistentDataPath
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string temporaryCachePath
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string absoluteURL
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string unityVersion
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string version
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static string installerName
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static ApplicationInstallMode installMode
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return ApplicationInstallMode.Unknown;
		}
	}

	public static string cloudProjectId
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static int targetFrameRate
	{
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public static RuntimePlatform platform
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return RuntimePlatform.OSXEditor;
		}
	}

	public static SystemLanguage systemLanguage
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return SystemLanguage.Afrikaans;
		}
	}

	public static NetworkReachability internetReachability
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return NetworkReachability.NotReachable;
		}
	}

	public static bool isEditor => false;

	public static event LowMemoryCallback lowMemory
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event LogCallback logMessageReceived
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event LogCallback logMessageReceivedThreaded
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action<string> deepLinkActivated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action quitting
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void Quit(int exitCode)
	{
	}

	public static void Quit()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void OpenURL(string url)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetLogCallbackDefined(bool defined)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static StackTraceLogType GetStackTraceLogType(LogType logType)
	{
		return StackTraceLogType.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void SetStackTraceLogType(LogType logType, StackTraceLogType stackTraceType)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void CallLowMemory()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static bool Internal_ApplicationWantsToQuit()
	{
		return false;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_ApplicationQuit()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_ApplicationUnload()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void InvokeOnBeforeRender()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void InvokeFocusChanged(bool focus)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void InvokeDeepLinkActivated(string url)
	{
	}

	[Obsolete]
	public static void RegisterLogCallback(LogCallback handler)
	{
	}

	private static void RegisterLogCallback(LogCallback handler, bool threaded)
	{
	}
}

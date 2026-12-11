using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering;

[UnityEngine.Scripting.RequiredByNativeCode]
public static class ScriptableRuntimeReflectionSystemSettings
{
	private static ScriptableRuntimeReflectionSystemWrapper s_Instance;

	private static IScriptableRuntimeReflectionSystem Internal_ScriptableRuntimeReflectionSystemSettings_system
	{
		[UnityEngine.Scripting.RequiredByNativeCode]
		set
		{
		}
	}

	private static ScriptableRuntimeReflectionSystemWrapper Internal_ScriptableRuntimeReflectionSystemSettings_instance
	{
		[UnityEngine.Scripting.RequiredByNativeCode]
		get
		{
			return null;
		}
	}

	[RuntimeInitializeOnLoadMethod]
	private static void ScriptingDirtyReflectionSystemInstance()
	{
	}
}

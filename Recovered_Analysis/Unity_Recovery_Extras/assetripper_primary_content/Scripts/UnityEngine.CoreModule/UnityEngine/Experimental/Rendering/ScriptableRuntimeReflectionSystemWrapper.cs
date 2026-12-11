using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering;

[UnityEngine.Scripting.RequiredByNativeCode]
internal class ScriptableRuntimeReflectionSystemWrapper
{
	internal IScriptableRuntimeReflectionSystem implementation { get; set; }

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes(out bool result)
	{
		result = default;
	}
}

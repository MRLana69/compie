using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.PlayerLoop;

[StructLayout((LayoutKind)0, Size = 1)]
[UnityEngine.Scripting.RequiredByNativeCode]
public struct Update
{
	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ScriptRunBehaviourUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct DirectorUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ScriptRunDelayedDynamicFrameRate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ScriptRunDelayedTasks
	{
	}
}

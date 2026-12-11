using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.LowLevel;

[UnityEngine.Bindings.NativeType]
[UnityEngine.Scripting.RequiredByNativeCode]
internal struct PlayerLoopSystemInternal
{
	public Type type;

	public PlayerLoopSystem.UpdateFunction updateDelegate;

	public IntPtr updateFunction;

	public IntPtr loopConditionFunction;

	public int numSubSystems;
}

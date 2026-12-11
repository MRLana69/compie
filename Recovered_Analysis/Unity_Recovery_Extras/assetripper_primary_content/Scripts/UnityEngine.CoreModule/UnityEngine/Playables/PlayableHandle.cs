using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.UsedByNativeCode]
public struct PlayableHandle : IEquatable<PlayableHandle>
{
	internal IntPtr m_Handle;

	internal uint m_Version;

	private static readonly PlayableHandle m_Null;

	public static PlayableHandle Null => default;

	internal T GetObject<T>() where T : class, IPlayableBehaviour
	{
		return null;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal bool IsPlayableOfType<T>()
	{
		return false;
	}

	internal Playable GetInput(int inputPort)
	{
		return default;
	}

	internal bool SetInputWeight(int inputIndex, float weight)
	{
		return false;
	}

	internal float GetInputWeight(int inputIndex)
	{
		return 0f;
	}

	internal void Destroy()
	{
	}

	public static bool operator ==(PlayableHandle x, PlayableHandle y)
	{
		return false;
	}

	public override bool Equals(object p)
	{
		return false;
	}

	public bool Equals(PlayableHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs)
	{
		return false;
	}

	internal bool CheckInputBounds(int inputIndex)
	{
		return false;
	}

	internal bool CheckInputBounds(int inputIndex, bool acceptAny)
	{
		return false;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal bool IsValid()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal Type GetPlayableType()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal void SetScriptInstance(object scriptInstance)
	{
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal PlayState GetPlayState()
	{
		return PlayState.Paused;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal void Play()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal void Pause()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal void SetSpeed(double value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal double GetTime()
	{
		return 0.0;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal void SetTime(double value)
	{
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal bool IsDone()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal double GetDuration()
	{
		return 0.0;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal void SetDuration(double value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal void SetPropagateSetTime(bool value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal PlayableGraph GetGraph()
	{
		return default;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal int GetInputCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal void SetInputCount(int value)
	{
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal void SetInputWeight(PlayableHandle input, float weight)
	{
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal void SetTraversalMode(PlayableTraversalMode mode)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal DirectorWrapMode GetTimeWrapMode()
	{
		return DirectorWrapMode.Hold;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal void SetTimeWrapMode(DirectorWrapMode mode)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private object GetScriptInstance()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private PlayableHandle GetInputHandle(int index)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetInputWeightFromIndex(int index, float weight)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private float GetInputWeightFromIndex(int index)
	{
		return 0f;
	}

	private static bool IsValid_Injected(ref PlayableHandle _unity_self)
	{
		return false;
	}

	private static Type GetPlayableType_Injected(ref PlayableHandle _unity_self)
	{
		return null;
	}

	private static void SetScriptInstance_Injected(ref PlayableHandle _unity_self, object scriptInstance)
	{
	}

	private static PlayState GetPlayState_Injected(ref PlayableHandle _unity_self)
	{
		return PlayState.Paused;
	}

	private static void Play_Injected(ref PlayableHandle _unity_self)
	{
	}

	private static void Pause_Injected(ref PlayableHandle _unity_self)
	{
	}

	private static void SetSpeed_Injected(ref PlayableHandle _unity_self, double value)
	{
	}

	private static double GetTime_Injected(ref PlayableHandle _unity_self)
	{
		return 0.0;
	}

	private static void SetTime_Injected(ref PlayableHandle _unity_self, double value)
	{
	}

	private static bool IsDone_Injected(ref PlayableHandle _unity_self)
	{
		return false;
	}

	private static double GetDuration_Injected(ref PlayableHandle _unity_self)
	{
		return 0.0;
	}

	private static void SetDuration_Injected(ref PlayableHandle _unity_self, double value)
	{
	}

	private static void SetPropagateSetTime_Injected(ref PlayableHandle _unity_self, bool value)
	{
	}

	private static void GetGraph_Injected(ref PlayableHandle _unity_self, out PlayableGraph ret)
	{
		ret = default;
	}

	private static int GetInputCount_Injected(ref PlayableHandle _unity_self)
	{
		return 0;
	}

	private static void SetInputCount_Injected(ref PlayableHandle _unity_self, int value)
	{
	}

	private static void SetInputWeight_Injected(ref PlayableHandle _unity_self, ref PlayableHandle input, float weight)
	{
	}

	private static void SetTraversalMode_Injected(ref PlayableHandle _unity_self, PlayableTraversalMode mode)
	{
	}

	private static DirectorWrapMode GetTimeWrapMode_Injected(ref PlayableHandle _unity_self)
	{
		return DirectorWrapMode.Hold;
	}

	private static void SetTimeWrapMode_Injected(ref PlayableHandle _unity_self, DirectorWrapMode mode)
	{
	}

	private static object GetScriptInstance_Injected(ref PlayableHandle _unity_self)
	{
		return null;
	}

	private static void GetInputHandle_Injected(ref PlayableHandle _unity_self, int index, out PlayableHandle ret)
	{
		ret = default;
	}

	private static void SetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index, float weight)
	{
	}

	private static float GetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index)
	{
		return 0f;
	}
}

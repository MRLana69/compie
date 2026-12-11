using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct AnimationClipPlayable : IPlayable, IEquatable<AnimationClipPlayable>
{
	private PlayableHandle m_Handle = default;

	public static AnimationClipPlayable Create(PlayableGraph graph, AnimationClip clip)
	{
		return default;
	}

	private static PlayableHandle CreateHandle(PlayableGraph graph, AnimationClip clip)
	{
		return default;
	}

	internal AnimationClipPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public static implicit operator Playable(AnimationClipPlayable playable)
	{
		return default;
	}

	public bool Equals(AnimationClipPlayable other)
	{
		return false;
	}

	public void SetApplyFootIK(bool value)
	{
	}

	internal void SetRemoveStartOffset(bool value)
	{
	}

	internal void SetOverrideLoopTime(bool value)
	{
	}

	internal void SetLoopTime(bool value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void SetRemoveStartOffsetInternal(ref PlayableHandle handle, bool value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void SetOverrideLoopTimeInternal(ref PlayableHandle handle, bool value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void SetLoopTimeInternal(ref PlayableHandle handle, bool value)
	{
	}

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle)
	{
		return false;
	}
}

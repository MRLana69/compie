using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
internal struct AnimationMotionXToDeltaPlayable : IPlayable, IEquatable<AnimationMotionXToDeltaPlayable>
{
	private PlayableHandle m_Handle = default;

	private static readonly AnimationMotionXToDeltaPlayable m_NullPlayable;

	public static AnimationMotionXToDeltaPlayable Create(PlayableGraph graph)
	{
		return default;
	}

	private static PlayableHandle CreateHandle(PlayableGraph graph)
	{
		return default;
	}

	private AnimationMotionXToDeltaPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public static implicit operator Playable(AnimationMotionXToDeltaPlayable playable)
	{
		return default;
	}

	public bool Equals(AnimationMotionXToDeltaPlayable other)
	{
		return false;
	}

	public void SetAbsoluteMotion(bool value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void SetAbsoluteMotionInternal(ref PlayableHandle handle, bool value)
	{
	}

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle)
	{
		return false;
	}
}

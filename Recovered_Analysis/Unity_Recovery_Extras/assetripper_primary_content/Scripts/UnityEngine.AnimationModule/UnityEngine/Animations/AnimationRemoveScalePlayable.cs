using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
internal struct AnimationRemoveScalePlayable : IPlayable, IEquatable<AnimationRemoveScalePlayable>
{
	private PlayableHandle m_Handle = default;

	private static readonly AnimationRemoveScalePlayable m_NullPlayable;

	public static AnimationRemoveScalePlayable Create(PlayableGraph graph, int inputCount)
	{
		return default;
	}

	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount)
	{
		return default;
	}

	internal AnimationRemoveScalePlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public static implicit operator Playable(AnimationRemoveScalePlayable playable)
	{
		return default;
	}

	public bool Equals(AnimationRemoveScalePlayable other)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle)
	{
		return false;
	}

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle)
	{
		return false;
	}
}

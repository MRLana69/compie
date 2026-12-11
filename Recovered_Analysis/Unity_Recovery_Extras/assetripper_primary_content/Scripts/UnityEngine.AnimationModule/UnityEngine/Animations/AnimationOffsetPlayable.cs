using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
internal struct AnimationOffsetPlayable : IPlayable, IEquatable<AnimationOffsetPlayable>
{
	private PlayableHandle m_Handle = default;

	private static readonly AnimationOffsetPlayable m_NullPlayable;

	public static AnimationOffsetPlayable Create(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount)
	{
		return default;
	}

	private static PlayableHandle CreateHandle(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount)
	{
		return default;
	}

	internal AnimationOffsetPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public static implicit operator Playable(AnimationOffsetPlayable playable)
	{
		return default;
	}

	public bool Equals(AnimationOffsetPlayable other)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, Vector3 position, Quaternion rotation, ref PlayableHandle handle)
	{
		return false;
	}

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref Vector3 position, ref Quaternion rotation, ref PlayableHandle handle)
	{
		return false;
	}
}

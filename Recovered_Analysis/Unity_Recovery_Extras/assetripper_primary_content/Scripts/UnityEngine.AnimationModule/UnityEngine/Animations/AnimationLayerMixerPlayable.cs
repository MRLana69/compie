using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct AnimationLayerMixerPlayable : IPlayable, IEquatable<AnimationLayerMixerPlayable>
{
	private PlayableHandle m_Handle = default;

	private static readonly AnimationLayerMixerPlayable m_NullPlayable;

	public static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount = 0)
	{
		return default;
	}

	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0)
	{
		return default;
	}

	internal AnimationLayerMixerPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public static implicit operator Playable(AnimationLayerMixerPlayable playable)
	{
		return default;
	}

	public bool Equals(AnimationLayerMixerPlayable other)
	{
		return false;
	}

	public void SetLayerMaskFromAvatarMask(uint layerIndex, AvatarMask mask)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void SetLayerMaskFromAvatarMaskInternal(ref PlayableHandle handle, uint layerIndex, AvatarMask mask)
	{
	}

	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle)
	{
		return false;
	}
}

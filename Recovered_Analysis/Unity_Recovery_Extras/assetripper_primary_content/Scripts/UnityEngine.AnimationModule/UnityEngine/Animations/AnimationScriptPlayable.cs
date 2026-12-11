using System;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct AnimationScriptPlayable : IPlayable, IEquatable<AnimationScriptPlayable>
{
	private PlayableHandle m_Handle = default;

	private static readonly AnimationScriptPlayable m_NullPlayable;

	internal AnimationScriptPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public bool Equals(AnimationScriptPlayable other)
	{
		return false;
	}
}

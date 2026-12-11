using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct AnimationPlayableOutput : IPlayableOutput
{
	private PlayableOutputHandle m_Handle = default;

	public static AnimationPlayableOutput Null => default;

	public static AnimationPlayableOutput Create(PlayableGraph graph, string name, Animator target)
	{
		return default;
	}

	internal AnimationPlayableOutput(PlayableOutputHandle handle)
	{
	}

	public PlayableOutputHandle GetHandle()
	{
		return default;
	}

	public static implicit operator PlayableOutput(AnimationPlayableOutput output)
	{
		return default;
	}

	public static explicit operator AnimationPlayableOutput(PlayableOutput output)
	{
		return default;
	}

	public void SetTarget(Animator value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void InternalSetTarget(ref PlayableOutputHandle handle, Animator target)
	{
	}
}

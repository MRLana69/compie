using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Audio;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct AudioPlayableOutput : IPlayableOutput
{
	private PlayableOutputHandle m_Handle = default;

	internal AudioPlayableOutput(PlayableOutputHandle handle)
	{
	}

	public PlayableOutputHandle GetHandle()
	{
		return default;
	}

	public static explicit operator AudioPlayableOutput(PlayableOutput output)
	{
		return default;
	}

	public void SetEvaluateOnSeek(bool value)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void InternalSetEvaluateOnSeek(ref PlayableOutputHandle output, bool value)
	{
	}
}

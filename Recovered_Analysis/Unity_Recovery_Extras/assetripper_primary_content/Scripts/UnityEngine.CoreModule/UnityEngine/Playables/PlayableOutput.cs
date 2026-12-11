using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct PlayableOutput : IPlayableOutput, IEquatable<PlayableOutput>
{
	private PlayableOutputHandle m_Handle = default;

	private static readonly PlayableOutput m_NullPlayableOutput;

	public static PlayableOutput Null => default;

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal PlayableOutput(PlayableOutputHandle handle)
	{
	}

	public PlayableOutputHandle GetHandle()
	{
		return default;
	}

	public bool IsPlayableOutputOfType<T>() where T : struct, IPlayableOutput
	{
		return false;
	}

	public bool Equals(PlayableOutput other)
	{
		return false;
	}
}

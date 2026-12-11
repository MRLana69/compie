using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct Playable : IPlayable, IEquatable<Playable>
{
	private PlayableHandle m_Handle = default;

	private static readonly Playable m_NullPlayable;

	public static Playable Null => default;

	public static Playable Create(PlayableGraph graph, int inputCount = 0)
	{
		return default;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal Playable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public Type GetPlayableType()
	{
		return null;
	}

	public bool Equals(Playable other)
	{
		return false;
	}
}

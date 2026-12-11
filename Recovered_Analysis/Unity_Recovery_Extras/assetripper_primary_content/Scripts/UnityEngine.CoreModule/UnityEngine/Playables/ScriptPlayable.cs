using System;

namespace UnityEngine.Playables;

public struct ScriptPlayable<T> : IPlayable, IEquatable<ScriptPlayable<T>> where T : class, IPlayableBehaviour, new()
{
	private PlayableHandle m_Handle = default;

	private static readonly ScriptPlayable<T> m_NullPlayable;

	public static ScriptPlayable<T> Null => default;

	public static ScriptPlayable<T> Create(PlayableGraph graph, int inputCount = 0)
	{
		return default;
	}

	public static ScriptPlayable<T> Create(PlayableGraph graph, T template, int inputCount = 0)
	{
		return default;
	}

	private static PlayableHandle CreateHandle(PlayableGraph graph, T template, int inputCount)
	{
		return default;
	}

	private static object CreateScriptInstance()
	{
		return null;
	}

	private static object CloneScriptInstance(IPlayableBehaviour source)
	{
		return null;
	}

	private static object CloneScriptInstanceFromEngineObject(Object source)
	{
		return null;
	}

	private static object CloneScriptInstanceFromIClonable(ICloneable source)
	{
		return null;
	}

	internal ScriptPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public T GetBehaviour()
	{
		return null;
	}

	public static implicit operator Playable(ScriptPlayable<T> playable)
	{
		return default;
	}

	public static explicit operator ScriptPlayable<T>(Playable playable)
	{
		return default;
	}

	public bool Equals(ScriptPlayable<T> other)
	{
		return false;
	}
}

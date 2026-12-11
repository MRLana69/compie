using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct ScriptPlayableOutput : IPlayableOutput
{
	private PlayableOutputHandle m_Handle = default;

	public static ScriptPlayableOutput Null => default;

	public static ScriptPlayableOutput Create(PlayableGraph graph, string name)
	{
		return default;
	}

	internal ScriptPlayableOutput(PlayableOutputHandle handle)
	{
	}

	public PlayableOutputHandle GetHandle()
	{
		return default;
	}

	public static implicit operator PlayableOutput(ScriptPlayableOutput output)
	{
		return default;
	}
}
